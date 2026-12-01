using System.Runtime.InteropServices.JavaScript;
using CeciliaIvan_RefugiAPI.Data;
using CeciliaIvan_RefugiAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CeciliaIvan_RefugiAPI.Services;

public class AdoptantService
{
    private readonly RefugiContext _context;

    public AdoptantService(RefugiContext context)
    {
        _context = context;
    }
    public async Task<IActionResult> GetTots()
    {
        List<Adoptant> llista = _context.Adoptants
            .OrderBy(a => a.AdoptantID)
            .ToList();
        return new OkObjectResult(llista);
        
    }
    public async Task<IActionResult> GetAnimalsDelsAdoptants(string dni)
    {
        Adoptant? p = await _context.Adoptants.FindAsync(dni);
        if (p == null)
        {
            return new NotFoundObjectResult($"No existeix el adoptant amb dni {dni}");  // 404
        }

        if (p.Animals.Count <= 0)
        {
            return new NotFoundObjectResult($"L'adoptant {dni} no te animals");  // 404

        }
        List<Animal> lista = p.Animals.ToList();
        return new OkObjectResult(lista);  // 200 + JSON
        
    }
    public async Task<IActionResult> Adoptar(string dni, string codiXip)
    {
        Adoptant? adop = await _context.Adoptants.FirstOrDefaultAsync(a => a.DNI == dni);
        Animal? ani = await _context.Animals.FirstOrDefaultAsync(a => a.Xip.Codi == codiXip);
        if (adop == null)
        {
            return new NotFoundObjectResult("el adoptant no existeix");  // 404

        }
        
        if (ani == null )
        {
            return new NotFoundObjectResult("El animal no existeix");  // 404
        }

        

        if (ani.EstaAdoptat)
        {
            return new ConflictObjectResult($"{ani.Nom} ja esta adoptat");  // 409
        }

        if (ani.Especie == Especie.GOS && !adop.TeJardi)
        {
            return new NotFoundObjectResult($"L'adoptant no te jardi i l'animal es un gos");     // 400
        }

        if (adop.Animals.Count >= 3)
        {
            return new ConflictObjectResult($"L'adoptant ja te el maxim d'adopcions");  // 409

        }
        ani.EstaAdoptat = true;
        ani.DataAdopcio = DateTime.Now;
        if(ani.Voluntaris.Count>0)
        {
            ani.Voluntaris.Clear();
        }
        adop.Animals.Add(ani);
        
        await _context.SaveChangesAsync();
        return new OkObjectResult($"{adop.Nom} ha adoptat a {ani.Nom}");  // 200
    }
    //--------------------------------------------------------------------------
    
    public bool AdoptarAntic(string DNI, string codiXip)
    {
        Adoptant? a = _context.Adoptants.FirstOrDefault(a=>a.DNI==DNI);
        if(a== null) { Console.WriteLine("No existeix el adoptant"); return false; }

        Animal? an = _context.Animals.FirstOrDefault(an =>an.Xip.Codi == codiXip);
        if(an==null) { Console.WriteLine("No existeix el animal"); return false; }
        if (an.EstaAdoptat){ Console.WriteLine("L'animal ja esta adoptat"); return false; }
        if(an.Especie==Especie.GOS&&!a.TeJardi){ Console.WriteLine("Es un gos i l'adoptant no te jardi"); return false; }
        if(a.Animals.Count>=3){ Console.WriteLine("Ja te el maxim de 3 animals"); return false; }
        
        
        an.EstaAdoptat = true;
        an.DataAdopcio = DateTime.Now;
        if(an.Voluntaris.Count>0)
        {
            an.Voluntaris.Clear();
        }
        a.Animals.Add(an);

        _context.SaveChanges();
        Console.WriteLine("S'ha adoptat correctament l'animal amb nom "+an.Nom);
        return true;
    }

    public bool Retornar(string codiXip)
    {
        Animal? an = _context.Animals.FirstOrDefault(an =>an.Xip.Codi == codiXip);
        if(an==null) { Console.WriteLine("No existeix el animal"); return false; }
        if (!an.EstaAdoptat){ Console.WriteLine("L'animal no esta adoptat"); return false; }
        Adoptant? a =an.Adoptant;
        an.EstaAdoptat = false;
        an.Adoptant = null;
        an.DataAdopcio = null;
        an.DataEntrada = DateTime.Now;
        if(a!=null) a.Animals.Remove(an);

        
        _context.SaveChanges();
        Console.WriteLine("S'ha retornat correctament l'animal amb nom " + an.Nom);
        return true;
    }

    public void LlistatAdoptants(int minAnimals)
    {
        var adoptants = _context.Adoptants
            .Where(a => a.Animals.Count >= minAnimals)
            .OrderByDescending(a => a.Animals.Count)
            .Select(a => new {NomComplet = a.Nom +" "+a.Cognoms, NumAnimals = a.Animals.Count})
            .ToList();
        
        Console.WriteLine("L'adoptants am com a minim "+minAnimals+" animals");
        foreach (var a in adoptants)
        {
            Console.WriteLine($"{a.NomComplet}: {a.NumAnimals} animals");
        }
    }
}

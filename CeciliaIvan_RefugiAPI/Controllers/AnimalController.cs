using System.ComponentModel.DataAnnotations;
using CeciliaIvan_RefugiAPI.DTOs;
using CeciliaIvan_RefugiAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace CeciliaIvan_RefugiAPI.Controllers;
[ApiController]
[Route("api/animals")]
public class AnimalController : ControllerBase
{
    private readonly AnimalService _animalService;
 
    public AnimalController(AnimalService animalService)
    {
        _animalService = animalService;
    }
 
    [HttpGet("")]
    public async Task<IActionResult> GetTots()
    {
        return await _animalService.GetTots();
    }
    [HttpGet("{id}")]  
    public async Task<IActionResult> GetAnimal(int id)
    {
        return await _animalService.GetAnimal(id);
    }
    
    [HttpGet("especie")]
    public async Task<IActionResult> GetDisponibles(string text)
    {
        return await _animalService.GetDisponibles(text);
    }
    
    [HttpGet("codi")]
    public async Task<IActionResult> CercaPerXip(string text)
    {
        return await _animalService.CercaPerXip(text);
    }
    [HttpPost]                                  
    public async Task<IActionResult> CrearAnimal(AnimalDTO dto)
    {
        return await _animalService.CrearAnimal(dto);
    }
    [HttpDelete("{id}")]   
    public async Task<IActionResult> EsborrarAnimals(int id)
    {
        return await _animalService.EsborrarAnimal(id);
    }
    [HttpPut("/api/animals/{id}")]  
    public async Task<IActionResult> CanviarDades(int id,[FromQuery] string? nom, [FromQuery, Range(0.1,100)] double? pes)
    {
        return await _animalService.CanviarDades(id,nom,pes);
    }


}
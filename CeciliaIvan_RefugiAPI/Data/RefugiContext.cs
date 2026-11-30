using CeciliaIvan_RefugiAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace CeciliaIvan_RefugiAPI.Data;

public class RefugiContext : DbContext
{
    public RefugiContext(DbContextOptions<RefugiContext> options) :base(options){}
    
    public DbSet<Animal> Animals { get; set; }
    public DbSet<Xip> Xips { get; set; }
    public DbSet<Adoptant> Adoptants { get; set; }
    public DbSet<Voluntari>  Voluntaris { get; set; }
    public DbSet<Visita>  Visites { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //Ej1
        modelBuilder.Entity<Animal>()
            .HasOne(a => a.Xip)
            .WithOne(x => x.Animal)
            .HasForeignKey<Animal>("XipID")    
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
        
        
        modelBuilder.Entity<Animal>()
            .Property(a => a.Especie)
            .HasConversion<string>();
        //Ej2
        modelBuilder.Entity<Animal>()
            .HasOne(an => an.Adoptant)
            .WithMany(ad => ad.Animals)
            .HasForeignKey(a=>a.AdoptantID)
            .OnDelete(DeleteBehavior.Cascade);
        //Ej3
        modelBuilder.Entity<Animal>()
            .HasMany(v => v.Voluntaris)
            .WithMany(an => an.Animals)
            .UsingEntity(c => c.ToTable("Cura"));
        //Ej4
        modelBuilder.Entity<Animal>()
            .HasOne(c => c.Mare)
            .WithMany(m => m.Cries)
            .HasForeignKey("MareID")
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);
        //Ej6
        modelBuilder.Entity<Visita>()
            .HasOne(a => a.AnimalVisitat)
            .WithMany(an => an.Visites)
            .HasForeignKey("AnimalID")
            .OnDelete(DeleteBehavior.Cascade);


    }
}
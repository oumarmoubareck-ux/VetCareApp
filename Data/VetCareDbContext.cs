using Microsoft.EntityFrameworkCore;
using VetCareApp.Models;

namespace VetCareApp.Data;

public class VetCareDbContext : DbContext
{
    public VetCareDbContext(DbContextOptions<VetCareDbContext> options) : base(options) { }

    public DbSet<Personne> Personnes => Set<Personne>();
    public DbSet<Proprietaire> Proprietaires => Set<Proprietaire>();
    public DbSet<Veterinaire> Veterinaires => Set<Veterinaire>();
    public DbSet<Animal> Animaux => Set<Animal>();
    public DbSet<Consultation> Consultations => Set<Consultation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Personne>().UseTpcMappingStrategy();
        modelBuilder.Entity<Proprietaire>().ToTable("Proprietaires");
        modelBuilder.Entity<Veterinaire>().ToTable("Veterinaires");

        modelBuilder.Entity<Veterinaire>()
            .HasIndex(v => v.Matricule).IsUnique();

        modelBuilder.Entity<Animal>()
            .HasIndex(a => a.NumeroPuce)
            .IsUnique()
            .HasFilter("[NumeroPuce] IS NOT NULL");

        modelBuilder.Entity<Proprietaire>()
            .HasMany(p => p.Animaux)
            .WithOne(a => a.Proprietaire)
            .HasForeignKey(a => a.ProprietaireId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Veterinaire>()
            .HasMany(v => v.Consultations)
            .WithOne(c => c.Veterinaire)
            .HasForeignKey(c => c.VeterinaireId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Animal>()
            .HasMany(a => a.Consultations)
            .WithOne(c => c.Animal)
            .HasForeignKey(c => c.AnimalId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Consultation>()
            .Property(c => c.Statut)
            .HasConversion<string>()
            .HasMaxLength(20);
    }
}

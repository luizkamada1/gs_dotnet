using JobMatchApi.Models;
using Microsoft.EntityFrameworkCore;

namespace JobMatchApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Job> Jobs => Set<Job>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Job>(entity =>
        {
            entity.ToTable("JOBS");
            entity.HasKey(j => j.Id);

            entity.Property(j => j.Id)
                .HasColumnName("ID_JOB");

            entity.Property(j => j.Title)
                .HasColumnName("TITLE")
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(j => j.Description)
                .HasColumnName("DESCRIPTION")
                .HasMaxLength(4000);

            entity.Property(j => j.RequiredSkills)
                .HasColumnName("REQUIRED_SKILLS")
                .HasMaxLength(1000);

            entity.Property(j => j.WorkMode)
                .HasColumnName("WORK_MODE")
                .HasMaxLength(50);

            entity.Property(j => j.Location)
                .HasColumnName("LOCATION")
                .HasMaxLength(200);
        });

        // Seed examples so the API is testable even on a fresh DB (if you apply migrations + update)
        modelBuilder.Entity<Job>().HasData(
            new Job
            {
                Id = 1,
                Title = "Desenvolvedor .NET Júnior",
                Description = "Atuar no desenvolvimento de APIs para plataforma de matching de vagas.",
                RequiredSkills = ".NET; C#; EF Core; REST",
                WorkMode = "Remoto",
                Location = "São Paulo - SP"
            },
            new Job
            {
                Id = 2,
                Title = "Analista de Dados Pleno",
                Description = "Analisar dados de mercado de trabalho e sugerir trilhas de desenvolvimento.",
                RequiredSkills = "SQL; Power BI; Python",
                WorkMode = "Híbrido",
                Location = "São Paulo - SP"
            }
        );
    }
}

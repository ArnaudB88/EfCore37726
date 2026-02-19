using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace EfCore37726.Complex;

public class Project
{
    public Guid Id { get; set; }
    public Guid? ParentProjectId { get; set; }

    public virtual Project ParentProject { get; set; }
    public virtual ICollection<Project> ParentProjects { get; set; } = [];
    public virtual ICollection<ProjectOrganisatie> ProjectOrganisaties { get; set; } = [];

    public IList<KolomMetadata> KolomMetadata { get; set; } = [];
}

public class ProjectOrganisatie
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public bool IsInactief { get; set; }

    public virtual Project Project { get; set; }

    public IList<KolomMetadata> KolomMetadata { get; set; } = [];
}

public class KolomMetadata
{
    public string KolomNaam { get; set; }
    public DateTimeOffset? LaatsteXDatum { get; set; }
}

public class AppDbContext_Complex : DbContext
{
    private readonly string _connectionString;
    public AppDbContext_Complex(string connectionString)
    {
        _connectionString = connectionString;
    }

    public DbSet<Project> Projects { get; set; }
    public DbSet<ProjectOrganisatie> ProjectOrganisaties { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder
            .UseSqlServer(_connectionString, options => options
                .UseCompatibilityLevel(170))
            .UseLazyLoadingProxies()
            .LogTo(s => Debug.WriteLine(s), LogLevel.Information)
            .EnableDetailedErrors();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new ProjectEntityTypeConfiguration());
        modelBuilder.ApplyConfiguration(new ProjectOrganisatieEntityTypeConfiguration());
    }
}

public class ProjectEntityTypeConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.ToTable("Projects");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id).IsRequired();
        builder.Property(p => p.ParentProjectId);

        builder.HasOne(t => t.ParentProject)
            .WithMany(t => t.ParentProjects)
            .HasForeignKey(d => d.ParentProjectId)
            .HasConstraintName("FK_Project_Project");

        builder.ComplexCollection(t => t.KolomMetadata, builder => builder.ToJson());
    }
}

public class ProjectOrganisatieEntityTypeConfiguration : IEntityTypeConfiguration<ProjectOrganisatie>
{
    public void Configure(EntityTypeBuilder<ProjectOrganisatie> builder)
    {
        builder.ToTable("ProjectOrganisaties");
        builder.HasKey(po => po.Id);

        builder.Property(po => po.Id).IsRequired();
        builder.Property(po => po.ProjectId).IsRequired();
        builder.Property(po => po.IsInactief).IsRequired();

        builder.HasOne(t => t.Project)
            .WithMany(t => t.ProjectOrganisaties)
            .HasForeignKey(d => d.ProjectId)
            .HasConstraintName("FK_ProjectOrganisatie_Project");

        builder.ComplexCollection(t => t.KolomMetadata, builder => builder.ToJson());
    }
}

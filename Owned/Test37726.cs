using Microsoft.EntityFrameworkCore;

namespace EfCore37726.Owned;

internal static class Test37726
{
    public static void Test_As_OwnedEntityType(string connectionString)
    {
        using (var db = new AppDbContext_Owned(connectionString))
        {
            db.Database.EnsureCreated();
            db.Database.Migrate();

            var project = GetNewProject();
            db.Projects.Add(project);
            db.SaveChanges();

            var loaded = db.Projects
                .Where(p => p.Id == project.Id)
                .AsNoTracking()
                .Select(p => p.ProjectOrganisaties.Union(p.ParentProjects.SelectMany(p2 => p2.ProjectOrganisaties))
                    .GroupBy(po => po.Project.ParentProjectId ?? po.ProjectId)
                    .Select(g => new
                    {
                        Id = g.Key,
                        AantalInactief = g.Count(po => po.IsInactief)
                    })
                    .FirstOrDefault())
                .FirstOrDefault();
            Console.WriteLine($"OWNED: Loaded project: Id={loaded?.Id}, AantalInactief={loaded?.AantalInactief}");
        }
    }

    private static Project GetNewProject()
    {
        var project = new Project { Id = Guid.NewGuid() };
        project.KolomMetadata.Add(new KolomMetadata { KolomNaam = "Kolom1", LaatsteXDatum = DateTimeOffset.UtcNow });
        project.KolomMetadata.Add(new KolomMetadata { KolomNaam = "Kolom2", LaatsteXDatum = DateTimeOffset.UtcNow });
        project.ProjectOrganisaties.Add(new ProjectOrganisatie
        {
            Id = Guid.NewGuid(),
            IsInactief = true,
            KolomMetadata =
            [
                new KolomMetadata { KolomNaam = "Kolom3", LaatsteXDatum = DateTimeOffset.UtcNow },
                    new KolomMetadata { KolomNaam = "Kolom4", LaatsteXDatum = DateTimeOffset.UtcNow }
            ]
        });
        project.ProjectOrganisaties.Add(new ProjectOrganisatie
        {
            Id = Guid.NewGuid(),
            IsInactief = true,
            KolomMetadata =
            [
                new KolomMetadata { KolomNaam = "Kolom3", LaatsteXDatum = DateTimeOffset.UtcNow },
                    new KolomMetadata { KolomNaam = "Kolom4", LaatsteXDatum = DateTimeOffset.UtcNow }
            ]
        });
        project.ProjectOrganisaties.Add(new ProjectOrganisatie
        {
            Id = Guid.NewGuid(),
            IsInactief = false,
            KolomMetadata =
            [
                new KolomMetadata { KolomNaam = "Kolom3", LaatsteXDatum = DateTimeOffset.UtcNow },
                    new KolomMetadata { KolomNaam = "Kolom4", LaatsteXDatum = DateTimeOffset.UtcNow }
            ]
        });
        return project;
    }
}

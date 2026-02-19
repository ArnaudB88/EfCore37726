using Microsoft.EntityFrameworkCore;

namespace EfCore37726.Complex
{
    internal static class Test37726
    {
        public static void Test_As_ComplexEntityType(string connectionString)
        {
            using (var db = new AppDbContext_Complex(connectionString))
            {
                db.Database.EnsureCreated();
                db.Database.Migrate();

                var project = GetNewProject();
                db.Projects.Add(project);
                db.SaveChanges();

                var workaround = db.Projects
                    .Where(p => p.Id == project.Id)
                    .AsNoTracking()
                    .Select(p => p.ProjectOrganisaties.Select(po => new ProjOrgDto { Id = po.Id, ProjectId = po.ProjectId, IsInactief = po.IsInactief })
                            .Union(p.ParentProjects.SelectMany(p2 => p2.ProjectOrganisaties.Select(po => new ProjOrgDto { Id = po.Id, ProjectId = po.Project.ParentProjectId.Value, IsInactief = po.IsInactief })))
                        .GroupBy(po => po.ProjectId)
                        .Select(g => new
                        {
                            Id = g.Key,
                            AantalInactief = g.Count(po => po.IsInactief)
                        })
                        .FirstOrDefault())
                    .FirstOrDefault();
                Console.WriteLine($"COMPLEX: (workaround) Loaded project: Id={workaround?.Id}, AantalInactief={workaround?.AantalInactief}");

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
                Console.WriteLine($"COMPLEX: Loaded project: Id={loaded?.Id}, AantalInactief={loaded?.AantalInactief}");
            }
        }
        public class ProjOrgDto
        {
            public Guid Id { get; set; }
            public Guid ProjectId { get; set; }
            public bool IsInactief { get; set; }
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
}

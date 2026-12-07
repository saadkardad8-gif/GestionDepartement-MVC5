using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace GestionDepartement.Models
{
    /// <summary>
    /// Contexte Entity Framework 6 : il fait le lien entre les classes C# et la base SQL Server.
    /// Chaque DbSet correspond à une table.
    /// </summary>
    public class DepartementContext : DbContext
    {
        // "name=DepartementContext" : nom de la chaîne de connexion déclarée dans Web.config.
        public DepartementContext() : base("name=DepartementContext")
        {
            // La base est créée par le script SQL : Entity Framework ne doit ni la créer ni la modifier.
            Database.SetInitializer<DepartementContext>(null);
        }

        public DbSet<Filiere> Filieres { get; set; }
        public DbSet<Etudiant> Etudiants { get; set; }
        public DbSet<Enseignant> Enseignants { get; set; }
        public DbSet<Module> Modules { get; set; }
        public DbSet<Inscription> Inscriptions { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Pas de suppression en cascade automatique : les contrôleurs vérifient les données liées
            // et affichent un message clair au lieu de laisser la base supprimer ou refuser en silence.
            modelBuilder.Conventions.Remove<OneToManyCascadeDeleteConvention>();
            base.OnModelCreating(modelBuilder);
        }
    }
}

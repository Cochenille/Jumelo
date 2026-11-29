using Jumelo.Model;
using Microsoft.EntityFrameworkCore;

namespace Jumelo.Data
{
    public class JumeloDbContext : DbContext
    {
        public JumeloDbContext(DbContextOptions<JumeloDbContext> options) : base(options)
        {
        }

        public DbSet<Etudiant> Etudiants => Set<Etudiant>();
        public DbSet<Entreprise> Entreprises => Set<Entreprise>();
        public DbSet<Offre> Offres => Set<Offre>();
        public DbSet<Jumelage> Jumelages => Set<Jumelage>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Etudiant>().Property(etudiant => etudiant.Profil).HasConversion<string>();
            modelBuilder.Entity<Offre>().Property(offre => offre.ProfilRequis).HasConversion<string>();

            // JumelagesActifs est calculée à partir de Jumelages : EF ne doit pas y voir une deuxième relation.
            modelBuilder.Entity<Offre>().Ignore(offre => offre.JumelagesActifs);
            modelBuilder.Entity<Offre>().HasMany(offre => offre.Jumelages).WithOne(jumelage => jumelage.Offre)
                        .HasForeignKey(jumelage => jumelage.OffreId);
            modelBuilder.Entity<Etudiant>().HasMany(etudiant => etudiant.Jumelages).WithOne(jumelage => jumelage.Etudiant)
                        .HasForeignKey(jumelage => jumelage.EtudiantId);
        }
    }
}

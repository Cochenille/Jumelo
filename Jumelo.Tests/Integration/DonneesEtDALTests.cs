using Jumelo.Data;
using Jumelo.Model;
using Jumelo.Model.DAL;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Jumelo.Tests.Integration
{
    /// <summary>
    /// Tests d'intégration sur une base SQLite en mémoire : vérifient le mappage EF Core et les requêtes des DAL
    /// à partir des données de départ.
    /// </summary>
    public sealed class DonneesEtDALTests : IDisposable
    {
        private readonly SqliteConnection _connexion = new("Data Source=:memory:");

        public DonneesEtDALTests()
        {
            _connexion.Open();
            using JumeloDbContext contexte = NouveauContexte();
            contexte.Database.EnsureCreated();
            DonneesDeDepart.Ajouter(contexte, FabriqueDonnees.Moment.Date);
        }

        public void Dispose() => _connexion.Dispose();

        [Fact]
        public void ObtenirSansStage_ExclutLesEtudiantsJumelesMaisPasLesJumelagesAnnules()
        {
            using JumeloDbContext contexte = NouveauContexte();

            IReadOnlyList<Etudiant> sansStage = new EtudiantDAL(contexte).ObtenirSansStage();

            Assert.Equal(10, sansStage.Count);
            Assert.DoesNotContain(sansStage, etudiant => etudiant.Prenom is "Samuel" or "Olivier");
            Assert.Contains(sansStage, etudiant => etudiant.Prenom == "William");
        }

        [Fact]
        public void ObtenirToutes_ChargeLEntrepriseEtLesPlacesRestantes()
        {
            using JumeloDbContext contexte = NouveauContexte();

            IReadOnlyList<Offre> offres = new OffreDAL(contexte).ObtenirToutes();

            Assert.Equal(6, offres.Count);
            Offre web = offres.Single(offre => offre.Titre == "Développement Web");
            Assert.Equal("Studio Bleu Fleuve", web.Entreprise.Nom);
            Assert.True(web.EstComblee);
            Offre reseau = offres.Single(offre => offre.Titre == "Technicien réseau en entreprise");
            Assert.Equal(2, reseau.PlacesRestantes);
        }

        [Fact]
        public void Ajouter_JumelageRelu()
        {
            using (JumeloDbContext contexte = NouveauContexte())
            {
                Etudiant amina = contexte.Etudiants.Single(etudiant => etudiant.Prenom == "Amina");
                Offre soutien = contexte.Offres.Single(offre => offre.Titre == "Soutien applicatif et automatisation");
                new JumelageDAL(contexte).Ajouter(new Jumelage { Etudiant = amina, Offre = soutien, DateJumelage = FabriqueDonnees.Moment });
            }

            using JumeloDbContext relecture = NouveauContexte();
            Offre relue = new OffreDAL(relecture).ObtenirToutes().Single(offre => offre.Titre == "Soutien applicatif et automatisation");
            Assert.True(relue.EstComblee);
            Assert.Equal("Amina", Assert.Single(relue.JumelagesActifs).Etudiant.Prenom);
        }

        private JumeloDbContext NouveauContexte()
        {
            return new JumeloDbContext(new DbContextOptionsBuilder<JumeloDbContext>().UseSqlite(_connexion).Options);
        }
    }
}

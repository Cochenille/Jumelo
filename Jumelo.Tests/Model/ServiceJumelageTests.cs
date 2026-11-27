using Jumelo.Model;
using Jumelo.Model.Interfaces;
using Jumelo.Model.Jumelages;

namespace Jumelo.Tests.Model
{
    public class ServiceJumelageTests
    {
        private readonly Mock<IJumelageDAL> _jumelageDAL = new();
        private readonly Mock<IVerificateurCompatibilite> _verificateur = new();
        private readonly Mock<IHorloge> _horloge = new();
        private readonly ServiceJumelage _service;
        private readonly Etudiant _etudiant = FabriqueDonnees.Etudiant();
        private readonly Offre _offre = FabriqueDonnees.Offre(nombrePlaces: 1);

        public ServiceJumelageTests()
        {
            _horloge.Setup(horloge => horloge.Maintenant).Returns(FabriqueDonnees.Moment);
            _verificateur
                .Setup(verificateur => verificateur.TrouverIncompatibilites(It.IsAny<Etudiant>(), It.IsAny<Offre>()))
                .Returns(Array.Empty<string>());
            _service = new ServiceJumelage(_jumelageDAL.Object, _verificateur.Object, _horloge.Object);
        }

        [Fact]
        public void Jumeler_ProfilCompatible_EnregistreLeJumelageALaDateDuJour()
        {
            ResultatOperation resultat = _service.Jumeler(_etudiant, _offre);

            Assert.True(resultat.EstReussie);
            _jumelageDAL.Verify(dal => dal.Ajouter(It.Is<Jumelage>(jumelage =>
                jumelage.Etudiant == _etudiant && jumelage.Offre == _offre && jumelage.DateJumelage == FabriqueDonnees.Moment)), Times.Once);
        }

        [Fact]
        public void Jumeler_ProfilCompatible_OccupeUnePlaceEtDonneUnStage()
        {
            _service.Jumeler(_etudiant, _offre);

            Assert.True(_etudiant.AUnStage);
            Assert.Equal(0, _offre.PlacesRestantes);
        }

        [Fact]
        public void Jumeler_EtudiantQuiAUnStage_Refuse()
        {
            FabriqueDonnees.Jumeler(_etudiant, FabriqueDonnees.Offre());

            ResultatOperation resultat = _service.Jumeler(_etudiant, _offre);

            AssertRefus(resultat, "Léa Morin a déjà un stage.");
        }

        [Fact]
        public void Jumeler_OffreComblee_Refuse()
        {
            var autreEtudiant = new Etudiant { Id = 2, Prenom = "Amina", Nom = "Diallo" };
            FabriqueDonnees.Jumeler(autreEtudiant, _offre);

            ResultatOperation resultat = _service.Jumeler(_etudiant, _offre);

            AssertRefus(resultat, "Le stage « Développement .NET » chez Logiciels Boréal est comblé.");
        }

        [Fact]
        public void Jumeler_JumelageAnnule_LibereLaPlace()
        {
            var autreEtudiant = new Etudiant { Id = 2, Prenom = "Amina", Nom = "Diallo" };
            FabriqueDonnees.Jumeler(autreEtudiant, _offre).EstAnnule = true;

            ResultatOperation resultat = _service.Jumeler(_etudiant, _offre);

            Assert.True(resultat.EstReussie);
        }

        [Fact]
        public void Jumeler_ProfilIncompatible_RefuseSansRienModifier()
        {
            _verificateur
                .Setup(verificateur => verificateur.TrouverIncompatibilites(_etudiant, _offre))
                .Returns(new[] { "Le stage demande un permis de conduire." });

            ResultatOperation resultat = _service.Jumeler(_etudiant, _offre);

            AssertRefus(resultat, "Le stage demande un permis de conduire.");
            Assert.False(_etudiant.AUnStage);
            Assert.Equal(1, _offre.PlacesRestantes);
        }

        private void AssertRefus(ResultatOperation resultat, string motifAttendu)
        {
            Assert.False(resultat.EstReussie);
            Assert.Contains(motifAttendu, resultat.Erreurs);
            _jumelageDAL.Verify(dal => dal.Ajouter(It.IsAny<Jumelage>()), Times.Never);
        }
    }
}

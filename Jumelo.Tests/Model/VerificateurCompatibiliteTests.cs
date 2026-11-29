using Jumelo.Model;
using Jumelo.Model.Jumelages;

namespace Jumelo.Tests.Model
{
    public class VerificateurCompatibiliteTests
    {
        private readonly VerificateurCompatibilite _verificateur = new();

        [Fact]
        public void TrouverIncompatibilites_ProfilQuiConvient_RetourneVide()
        {
            IReadOnlyList<string> incompatibilites = _verificateur.TrouverIncompatibilites(FabriqueDonnees.Etudiant(), FabriqueDonnees.Offre());

            Assert.Empty(incompatibilites);
        }

        [Fact]
        public void TrouverIncompatibilites_AutreProfil_IndiqueLeProfilDemande()
        {
            Etudiant etudiant = FabriqueDonnees.Etudiant(profil: Profil.ReseauxEtSecurite);

            IReadOnlyList<string> incompatibilites = _verificateur.TrouverIncompatibilites(etudiant, FabriqueDonnees.Offre());

            Assert.Equal(new[] { "Le stage est réservé au profil Développement d'applications." }, incompatibilites);
        }

        [Fact]
        public void TrouverIncompatibilites_MoyenneSousLeMinimum_IndiqueLesDeuxMoyennes()
        {
            Etudiant etudiant = FabriqueDonnees.Etudiant(moyenne: 68);

            IReadOnlyList<string> incompatibilites = _verificateur.TrouverIncompatibilites(etudiant, FabriqueDonnees.Offre(moyenneMinimale: 70));

            Assert.Equal(new[] { "Le stage demande une moyenne d'au moins 70 % (Léa a 68 %)." }, incompatibilites);
        }

        [Fact]
        public void TrouverIncompatibilites_MoyenneEgaleAuMinimum_EstCompatible()
        {
            Etudiant etudiant = FabriqueDonnees.Etudiant(moyenne: 75);

            IReadOnlyList<string> incompatibilites = _verificateur.TrouverIncompatibilites(etudiant, FabriqueDonnees.Offre(moyenneMinimale: 75));

            Assert.Empty(incompatibilites);
        }

        [Fact]
        public void TrouverIncompatibilites_PermisRequisSansPermis_Refuse()
        {
            Offre offre = FabriqueDonnees.Offre();
            offre.PermisRequis = true;

            IReadOnlyList<string> incompatibilites = _verificateur.TrouverIncompatibilites(FabriqueDonnees.Etudiant(possedePermis: false), offre);

            Assert.Equal(new[] { "Le stage demande un permis de conduire." }, incompatibilites);
        }

        [Fact]
        public void TrouverIncompatibilites_AnglaisRequisSansAnglais_Refuse()
        {
            Offre offre = FabriqueDonnees.Offre();
            offre.AnglaisRequis = true;

            IReadOnlyList<string> incompatibilites = _verificateur.TrouverIncompatibilites(FabriqueDonnees.Etudiant(parleAnglais: false), offre);

            Assert.Equal(new[] { "Le stage se déroule en anglais." }, incompatibilites);
        }

        [Fact]
        public void TrouverIncompatibilites_PlusieursProblemes_LesIndiqueTous()
        {
            Offre offre = FabriqueDonnees.Offre(moyenneMinimale: 85);
            offre.PermisRequis = true;
            Etudiant etudiant = FabriqueDonnees.Etudiant(profil: Profil.ReseauxEtSecurite, moyenne: 70, possedePermis: false);

            IReadOnlyList<string> incompatibilites = _verificateur.TrouverIncompatibilites(etudiant, offre);

            Assert.Equal(3, incompatibilites.Count);
        }
    }
}

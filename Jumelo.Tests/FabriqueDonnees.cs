using Jumelo.Model;

namespace Jumelo.Tests
{
    internal static class FabriqueDonnees
    {
        /// <summary>Mardi 1er décembre 2026, 9 h : le « maintenant » de tous les tests, avant le début des stages.</summary>
        public static readonly DateTime Moment = new(2026, 12, 1, 9, 0, 0);

        public static Etudiant Etudiant(Profil profil = Profil.DeveloppementApplications, int moyenne = 80,
                                        bool possedePermis = true, bool parleAnglais = true)
        {
            return new Etudiant
            {
                Id = 1,
                Prenom = "Léa",
                Nom = "Morin",
                Profil = profil,
                Moyenne = moyenne,
                PossedePermis = possedePermis,
                ParleAnglais = parleAnglais
            };
        }

        public static Offre Offre(Profil profilRequis = Profil.DeveloppementApplications, int moyenneMinimale = 70, int nombrePlaces = 2)
        {
            return new Offre
            {
                Id = 1,
                Entreprise = new Entreprise { Id = 1, Nom = "Logiciels Dumont", Ville = "Québec" },
                EntrepriseId = 1,
                Titre = "Développement .NET",
                ProfilRequis = profilRequis,
                MoyenneMinimale = moyenneMinimale,
                NombrePlaces = nombrePlaces
            };
        }

        /// <summary>Jumelage actif, ajouté aux listes de l'étudiant et de l'offre comme le fait le service.</summary>
        public static Jumelage Jumeler(Etudiant etudiant, Offre offre)
        {
            var jumelage = new Jumelage { Etudiant = etudiant, Offre = offre, DateJumelage = Moment.AddDays(-3) };
            etudiant.Jumelages.Add(jumelage);
            offre.Jumelages.Add(jumelage);
            return jumelage;
        }
    }
}

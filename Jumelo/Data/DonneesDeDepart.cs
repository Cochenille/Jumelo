using Jumelo.Model;

namespace Jumelo.Data
{
    /// <summary>
    /// Finissants, entreprises et offres de la cohorte de l'automne, tels que saisis par l'équipe précédente.
    /// Les noms de personnes et d'entreprises sont fictifs.
    /// </summary>
    public static class DonneesDeDepart
    {
        private const Profil Developpement = Profil.DeveloppementApplications;
        private const Profil Reseaux = Profil.ReseauxEtSecurite;

        public static void Ajouter(JumeloDbContext contexte, DateTime aujourdhui)
        {
            Offres offres = AjouterOffres(contexte);
            Etudiants etudiants = AjouterEtudiants(contexte);
            AjouterJumelages(contexte, offres, etudiants, aujourdhui.Date);
            contexte.SaveChanges();
        }

        private static Offres AjouterOffres(JumeloDbContext contexte)
        {
            var boreal = new Entreprise { Nom = "Logiciels Boréal", Ville = "Québec" };
            var bleuFleuve = new Entreprise { Nom = "Studio Bleu Fleuve", Ville = "Québec" };
            var capDiamant = new Entreprise { Nom = "Assurances Cap-Diamant", Ville = "Québec" };
            var montmorency = new Entreprise { Nom = "Infra Montmorency", Ville = "Lévis" };
            var cegep = new Entreprise { Nom = "Service informatique du cégep", Ville = "Québec" };

            var offres = new Offres(
                DotNet: new Offre { Entreprise = boreal, Titre = "Développement .NET (WPF et API)", ProfilRequis = Developpement, MoyenneMinimale = 75, NombrePlaces = 2 },
                Web: new Offre { Entreprise = bleuFleuve, Titre = "Développement Web", ProfilRequis = Developpement, MoyenneMinimale = 70, AnglaisRequis = true, NombrePlaces = 1 },
                Soutien: new Offre { Entreprise = capDiamant, Titre = "Soutien applicatif et automatisation", ProfilRequis = Developpement, MoyenneMinimale = 80, NombrePlaces = 1 },
                Reseau: new Offre { Entreprise = montmorency, Titre = "Technicien réseau en entreprise", ProfilRequis = Reseaux, MoyenneMinimale = 70, PermisRequis = true, NombrePlaces = 2 },
                Securite: new Offre { Entreprise = montmorency, Titre = "Sécurité : surveillance et tests", ProfilRequis = Reseaux, MoyenneMinimale = 80, AnglaisRequis = true, NombrePlaces = 1 },
                Parc: new Offre { Entreprise = cegep, Titre = "Soutien technique et parc informatique", ProfilRequis = Reseaux, MoyenneMinimale = 65, NombrePlaces = 2 });

            contexte.Offres.AddRange(offres.DotNet, offres.Web, offres.Soutien, offres.Reseau, offres.Securite, offres.Parc);
            return offres;
        }

        private static Etudiants AjouterEtudiants(JumeloDbContext contexte)
        {
            var etudiants = new Etudiants(
                Samuel: new Etudiant { Prenom = "Samuel", Nom = "Côté", Profil = Developpement, Moyenne = 88, PossedePermis = true, ParleAnglais = true },
                Olivier: new Etudiant { Prenom = "Olivier", Nom = "Nguyen", Profil = Reseaux, Moyenne = 66, PossedePermis = true, ParleAnglais = true },
                William: new Etudiant { Prenom = "William", Nom = "Pelletier", Profil = Reseaux, Moyenne = 77 });

            contexte.Etudiants.AddRange(etudiants.Samuel, etudiants.Olivier, etudiants.William);
            contexte.Etudiants.AddRange(
                new Etudiant { Prenom = "Léa", Nom = "Morin", Profil = Developpement, Moyenne = 75, ParleAnglais = true },
                new Etudiant { Prenom = "Amina", Nom = "Diallo", Profil = Developpement, Moyenne = 91, ParleAnglais = true },
                new Etudiant { Prenom = "Thomas", Nom = "Gagnon", Profil = Developpement, Moyenne = 68, PossedePermis = true },
                new Etudiant { Prenom = "Chloé", Nom = "Bergeron", Profil = Developpement, Moyenne = 79 },
                new Etudiant { Prenom = "Rosalie", Nom = "Fortin", Profil = Developpement, Moyenne = 82, PossedePermis = true, ParleAnglais = true },
                new Etudiant { Prenom = "Zoé", Nom = "Roy", Profil = Developpement, Moyenne = 73, ParleAnglais = true },
                new Etudiant { Prenom = "Félix", Nom = "Tremblay", Profil = Reseaux, Moyenne = 72, PossedePermis = true },
                new Etudiant { Prenom = "Maya", Nom = "Lefebvre", Profil = Reseaux, Moyenne = 84, ParleAnglais = true },
                new Etudiant { Prenom = "Gabriel", Nom = "Ouellet", Profil = Reseaux, Moyenne = 90, PossedePermis = true });
            return etudiants;
        }

        private static void AjouterJumelages(JumeloDbContext contexte, Offres offres, Etudiants etudiants, DateTime aujourdhui)
        {
            contexte.Jumelages.AddRange(
                new Jumelage { Etudiant = etudiants.Samuel, Offre = offres.Web, DateJumelage = aujourdhui.AddDays(-12) },
                new Jumelage { Etudiant = etudiants.Olivier, Offre = offres.Parc, DateJumelage = aujourdhui.AddDays(-8) },
                new Jumelage { Etudiant = etudiants.William, Offre = offres.Reseau, DateJumelage = aujourdhui.AddDays(-10), EstAnnule = true });
        }

        private sealed record Offres(Offre DotNet, Offre Web, Offre Soutien, Offre Reseau, Offre Securite, Offre Parc);

        private sealed record Etudiants(Etudiant Samuel, Etudiant Olivier, Etudiant William);
    }
}

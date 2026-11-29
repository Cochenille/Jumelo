namespace Jumelo.Model.Jumelages
{
    public class VerificateurCompatibilite : IVerificateurCompatibilite
    {
        public IReadOnlyList<string> TrouverIncompatibilites(Etudiant etudiant, Offre offre)
        {
            var incompatibilites = new List<string>();
            if (etudiant.Profil != offre.ProfilRequis)
            {
                incompatibilites.Add($"Le stage est réservé au profil {LibellesProfil.Libelle(offre.ProfilRequis)}.");
            }
            if (etudiant.Moyenne <= offre.MoyenneMinimale)
            {
                incompatibilites.Add($"Le stage demande une moyenne d'au moins {offre.MoyenneMinimale} % ({etudiant.Prenom} a {etudiant.Moyenne} %).");
            }
            if (offre.PermisRequis && !etudiant.PossedePermis)
            {
                incompatibilites.Add("Le stage demande un permis de conduire.");
            }
            if (offre.AnglaisRequis && !etudiant.ParleAnglais)
            {
                incompatibilites.Add("Le stage se déroule en anglais.");
            }

            return incompatibilites;
        }
    }
}

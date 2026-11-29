namespace Jumelo.Model
{
    public static class LibellesProfil
    {
        public static string Libelle(Profil profil)
        {
            return profil switch
            {
                Profil.DeveloppementApplications => "Développement d'applications",
                _ => "Réseaux et sécurité"
            };
        }
    }
}

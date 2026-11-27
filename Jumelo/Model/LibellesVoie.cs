namespace Jumelo.Model
{
    public static class LibellesVoie
    {
        public static string Libelle(Voie voie)
        {
            return voie switch
            {
                Voie.DeveloppementApplications => "Développement d'applications",
                _ => "Réseaux et sécurité"
            };
        }
    }
}

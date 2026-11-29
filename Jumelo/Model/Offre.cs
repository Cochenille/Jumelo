namespace Jumelo.Model
{
    /// <summary>Offre de stage d'une entreprise, pour un profil, avec un nombre de places.</summary>
    public class Offre
    {
        public int Id { get; set; }

        public int EntrepriseId { get; set; }

        public Entreprise Entreprise { get; set; } = null!;

        public string Titre { get; set; } = string.Empty;

        public Profil ProfilRequis { get; set; }

        public int MoyenneMinimale { get; set; }

        public bool PermisRequis { get; set; }

        public bool AnglaisRequis { get; set; }

        public int NombrePlaces { get; set; }

        public List<Jumelage> Jumelages { get; set; } = new();

        public IEnumerable<Jumelage> JumelagesActifs => Jumelages.Where(jumelage => !jumelage.EstAnnule);

        public int PlacesRestantes => NombrePlaces - JumelagesActifs.Count();

        public bool EstComblee => PlacesRestantes <= 0;

        public string Exigences
        {
            get
            {
                var elements = new List<string> { LibellesProfil.Libelle(ProfilRequis), $"moyenne de {MoyenneMinimale} % et plus" };
                if (PermisRequis)
                {
                    elements.Add("permis de conduire");
                }
                if (AnglaisRequis)
                {
                    elements.Add("anglais");
                }

                return string.Join(" · ", elements);
            }
        }
    }
}

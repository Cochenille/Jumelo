namespace Jumelo.Model
{
    public class Etudiant
    {
        public int Id { get; set; }

        public string Prenom { get; set; } = string.Empty;

        public string Nom { get; set; } = string.Empty;

        public Profil Profil { get; set; }

        /// <summary>Moyenne cumulative du programme, en pourcentage entier.</summary>
        public int Moyenne { get; set; }

        public bool PossedePermis { get; set; }

        public bool ParleAnglais { get; set; }

        public List<Jumelage> Jumelages { get; set; } = new();

        public string NomComplet => $"{Prenom} {Nom}";

        public bool AUnStage => Jumelages.Any(jumelage => !jumelage.EstAnnule);

        public string Description
        {
            get
            {
                var elements = new List<string> { LibellesProfil.Libelle(Profil), $"moyenne de {Moyenne} %" };
                if (PossedePermis)
                {
                    elements.Add("permis de conduire");
                }
                if (ParleAnglais)
                {
                    elements.Add("anglais");
                }

                return string.Join(" · ", elements);
            }
        }
    }
}

namespace Jumelo.Model
{
    /// <summary>Un étudiant placé sur une offre de stage. Un jumelage annulé reste dans l'historique.</summary>
    public class Jumelage
    {
        public int Id { get; set; }

        public int EtudiantId { get; set; }

        public Etudiant Etudiant { get; set; } = null!;

        public int OffreId { get; set; }

        public Offre Offre { get; set; } = null!;

        public DateTime DateJumelage { get; set; }

        public bool EstAnnule { get; set; }
    }
}

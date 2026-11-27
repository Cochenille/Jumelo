namespace Jumelo.Model.Jumelages
{
    public interface IVerificateurCompatibilite
    {
        IReadOnlyList<string> TrouverIncompatibilites(Etudiant etudiant, Offre offre);
    }
}

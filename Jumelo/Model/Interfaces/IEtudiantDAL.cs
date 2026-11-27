namespace Jumelo.Model.Interfaces
{
    public interface IEtudiantDAL
    {
        IReadOnlyList<Etudiant> ObtenirTous();

        /// <summary>Étudiants qui n'ont aucun jumelage actif, triés par nom.</summary>
        IReadOnlyList<Etudiant> ObtenirSansStage();
    }
}

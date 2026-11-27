namespace Jumelo.Model.Interfaces
{
    public interface IOffreDAL
    {
        /// <summary>Offres avec leur entreprise et leurs jumelages (actifs et annulés).</summary>
        IReadOnlyList<Offre> ObtenirToutes();
    }
}

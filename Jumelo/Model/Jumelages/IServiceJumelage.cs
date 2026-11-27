namespace Jumelo.Model.Jumelages
{
    public interface IServiceJumelage
    {
        ResultatOperation Jumeler(Etudiant etudiant, Offre offre);

        ResultatOperation Annuler(Jumelage jumelage);
    }
}

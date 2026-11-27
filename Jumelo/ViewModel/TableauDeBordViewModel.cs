using Jumelo.Model;
using Jumelo.Model.Interfaces;

namespace Jumelo.ViewModel
{
    public class TableauDeBordViewModel : BaseViewModel
    {
        public TableauDeBordViewModel(IEtudiantDAL etudiantDAL, IOffreDAL offreDAL)
        {
            Etudiants = etudiantDAL.ObtenirTous();
            Offres = offreDAL.ObtenirToutes();
        }

        public IReadOnlyList<Etudiant> Etudiants { get; }

        public IReadOnlyList<Offre> Offres { get; }
    }
}

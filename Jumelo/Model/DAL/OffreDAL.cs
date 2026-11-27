using Jumelo.Data;
using Jumelo.Model.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Jumelo.Model.DAL
{
    public class OffreDAL : IOffreDAL
    {
        private readonly JumeloDbContext _contexte;

        public OffreDAL(JumeloDbContext contexte)
        {
            _contexte = contexte;
        }

        public IReadOnlyList<Offre> ObtenirToutes()
        {
            return _contexte.Offres
                .Include(offre => offre.Entreprise)
                .Include(offre => offre.Jumelages).ThenInclude(jumelage => jumelage.Etudiant)
                .OrderBy(offre => offre.Entreprise.Nom)
                .ThenBy(offre => offre.Titre)
                .ToList();
        }
    }
}

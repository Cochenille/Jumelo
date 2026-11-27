using Jumelo.Data;
using Jumelo.Model.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Jumelo.Model.DAL
{
    public class EtudiantDAL : IEtudiantDAL
    {
        private readonly JumeloDbContext _contexte;

        public EtudiantDAL(JumeloDbContext contexte)
        {
            _contexte = contexte;
        }

        public IReadOnlyList<Etudiant> ObtenirTous()
        {
            return EtudiantsAvecJumelages().ToList();
        }

        public IReadOnlyList<Etudiant> ObtenirSansStage()
        {
            return EtudiantsAvecJumelages()
                .Where(etudiant => !etudiant.Jumelages.Any(jumelage => !jumelage.EstAnnule))
                .ToList();
        }

        private IQueryable<Etudiant> EtudiantsAvecJumelages()
        {
            return _contexte.Etudiants
                .Include(etudiant => etudiant.Jumelages).ThenInclude(jumelage => jumelage.Offre).ThenInclude(offre => offre.Entreprise)
                .OrderBy(etudiant => etudiant.Nom)
                .ThenBy(etudiant => etudiant.Prenom);
        }
    }
}

using Jumelo.Data;
using Jumelo.Model.Interfaces;

namespace Jumelo.Model.DAL
{
    public class JumelageDAL : IJumelageDAL
    {
        private readonly JumeloDbContext _contexte;

        public JumelageDAL(JumeloDbContext contexte)
        {
            _contexte = contexte;
        }

        public void Ajouter(Jumelage jumelage)
        {
            _contexte.Jumelages.Add(jumelage);
            _contexte.SaveChanges();
        }

        public void MettreAJour(Jumelage jumelage)
        {
            _contexte.Jumelages.Update(jumelage);
            _contexte.SaveChanges();
        }
    }
}

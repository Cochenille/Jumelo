using Jumelo.Model.Interfaces;

namespace Jumelo.Model.Jumelages
{
    public class ServiceJumelage : IServiceJumelage
    {
        private readonly IJumelageDAL _jumelageDAL;
        private readonly IVerificateurCompatibilite _verificateur;
        private readonly IHorloge _horloge;

        public ServiceJumelage(IJumelageDAL jumelageDAL, IVerificateurCompatibilite verificateur, IHorloge horloge)
        {
            _jumelageDAL = jumelageDAL;
            _verificateur = verificateur;
            _horloge = horloge;
        }

        public ResultatOperation Jumeler(Etudiant etudiant, Offre offre)
        {
            List<string> motifsRefus = TrouverMotifsRefus(etudiant, offre);
            if (motifsRefus.Count > 0)
            {
                return ResultatOperation.Echec(motifsRefus);
            }

            var jumelage = new Jumelage
            {
                Etudiant = etudiant,
                EtudiantId = etudiant.Id,
                Offre = offre,
                OffreId = offre.Id,
                DateJumelage = _horloge.Maintenant
            };
            etudiant.Jumelages.Add(jumelage);
            offre.Jumelages.Add(jumelage);
            _jumelageDAL.Ajouter(jumelage);
            return ResultatOperation.Reussite();
        }

        public ResultatOperation Annuler(Jumelage jumelage)
        {
            if (_horloge.Maintenant >= ReglesJumelage.DebutDesStages)
            {
                return ResultatOperation.Echec("Les stages sont commencés : un jumelage ne peut plus être annulé.");
            }

            jumelage.EstAnnule = true;
            _jumelageDAL.MettreAJour(jumelage);
            return ResultatOperation.Reussite();
        }

        private List<string> TrouverMotifsRefus(Etudiant etudiant, Offre offre)
        {
            var motifsRefus = new List<string>();
            if (etudiant.AUnStage)
            {
                motifsRefus.Add($"{etudiant.NomComplet} a déjà un stage.");
            }
            if (offre.EstComblee)
            {
                motifsRefus.Add($"Le stage « {offre.Titre} » chez {offre.Entreprise.Nom} est comblé.");
            }

            motifsRefus.AddRange(_verificateur.TrouverIncompatibilites(etudiant, offre));
            return motifsRefus;
        }
    }
}

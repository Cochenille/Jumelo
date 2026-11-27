using System.Collections.ObjectModel;
using System.Windows.Input;
using Jumelo.Model;
using Jumelo.Model.Interfaces;
using Jumelo.Model.Jumelages;
using Jumelo.Utils.Commands;

namespace Jumelo.ViewModel
{
    public class JumelageViewModel : BaseViewModel
    {
        private readonly IServiceJumelage _serviceJumelage;
        private Etudiant? _etudiantSelectionne;
        private Offre? _offreSelectionnee;
        private string _messageConfirmation = string.Empty;

        public JumelageViewModel(IEtudiantDAL etudiantDAL, IOffreDAL offreDAL, IServiceJumelage serviceJumelage)
        {
            _serviceJumelage = serviceJumelage;
            EtudiantsSansStage = new ObservableCollection<Etudiant>(etudiantDAL.ObtenirSansStage());
            Offres = new ObservableCollection<Offre>(offreDAL.ObtenirToutes());
            JumelerCommand = new RelayCommand(Jumeler, PeutJumeler);
        }

        public ObservableCollection<Etudiant> EtudiantsSansStage { get; }

        public ObservableCollection<Offre> Offres { get; }

        public ObservableCollection<string> MotifsRefus { get; } = new();

        public ICommand JumelerCommand { get; }

        public Etudiant? EtudiantSelectionne
        {
            get => _etudiantSelectionne;
            set
            {
                if (DefinirPropriete(ref _etudiantSelectionne, value))
                {
                    EffacerResultat();
                }
            }
        }

        public string DescriptionEtudiant => EtudiantSelectionne?.Description ?? "Choisissez un étudiant pour voir son profil.";

        public Offre? OffreSelectionnee
        {
            get => _offreSelectionnee;
            set
            {
                if (DefinirPropriete(ref _offreSelectionnee, value))
                {
                    EffacerResultat();
                }
            }
        }

        public string MessageConfirmation
        {
            get => _messageConfirmation;
            private set => DefinirPropriete(ref _messageConfirmation, value);
        }

        private bool PeutJumeler()
        {
            return EtudiantSelectionne is not null && OffreSelectionnee is not null;
        }

        private void Jumeler()
        {
            Etudiant etudiant = EtudiantSelectionne!;
            Offre offre = OffreSelectionnee!;

            ResultatOperation resultat = _serviceJumelage.Jumeler(etudiant, offre);
            if (resultat.EstReussie)
            {
                ConfirmerJumelage(etudiant, offre);
            }
            else
            {
                AfficherMotifsRefus(resultat.Erreurs);
            }
        }

        private void ConfirmerJumelage(Etudiant etudiant, Offre offre)
        {
            EtudiantsSansStage.Remove(etudiant);
            EtudiantSelectionne = null;
            OffreSelectionnee = null;
            RafraichirOffres();
            MessageConfirmation = $"{etudiant.NomComplet} fera son stage chez {offre.Entreprise.Nom} ({offre.Titre}).";
        }

        /// <summary>Les places restantes ne notifient pas leurs changements : on recrée les éléments de la liste.</summary>
        private void RafraichirOffres()
        {
            List<Offre> offres = Offres.ToList();
            Offres.Clear();
            foreach (Offre offre in offres)
            {
                Offres.Add(offre);
            }
        }

        private void AfficherMotifsRefus(IEnumerable<string> motifsRefus)
        {
            EffacerResultat();
            foreach (string motif in motifsRefus)
            {
                MotifsRefus.Add(motif);
            }
        }

        private void EffacerResultat()
        {
            MotifsRefus.Clear();
            MessageConfirmation = string.Empty;
        }
    }
}

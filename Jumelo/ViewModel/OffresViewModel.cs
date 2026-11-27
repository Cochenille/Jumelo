using System.Collections.ObjectModel;
using System.Windows.Input;
using Jumelo.Model;
using Jumelo.Model.Interfaces;
using Jumelo.Model.Jumelages;
using Jumelo.Utils.Commands;
using Jumelo.Utils.Services.Interfaces;

namespace Jumelo.ViewModel
{
    public class OffresViewModel : BaseViewModel
    {
        private readonly IServiceJumelage _serviceJumelage;
        private readonly IServiceDialogue _dialogue;
        private Offre? _offreSelectionnee;
        private Jumelage? _jumelageSelectionne;

        public OffresViewModel(IOffreDAL offreDAL, IServiceJumelage serviceJumelage, IServiceDialogue dialogue)
        {
            _serviceJumelage = serviceJumelage;
            _dialogue = dialogue;
            Offres = new ObservableCollection<Offre>(offreDAL.ObtenirToutes());
            AnnulerCommand = new RelayCommand(Annuler, () => JumelageSelectionne is not null);
        }

        public ObservableCollection<Offre> Offres { get; }

        public ObservableCollection<Jumelage> JumelagesDeLOffre { get; } = new();

        public ICommand AnnulerCommand { get; }

        public Offre? OffreSelectionnee
        {
            get => _offreSelectionnee;
            set
            {
                if (DefinirPropriete(ref _offreSelectionnee, value))
                {
                    ChargerJumelages();
                }
            }
        }

        public Jumelage? JumelageSelectionne
        {
            get => _jumelageSelectionne;
            set => DefinirPropriete(ref _jumelageSelectionne, value);
        }

        private void ChargerJumelages()
        {
            JumelagesDeLOffre.Clear();
            if (OffreSelectionnee is null)
            {
                return;
            }

            foreach (Jumelage jumelage in OffreSelectionnee.JumelagesActifs)
            {
                JumelagesDeLOffre.Add(jumelage);
            }
        }

        private void Annuler()
        {
            Jumelage jumelage = JumelageSelectionne!;
            if (!_dialogue.Confirmer($"Annuler le jumelage de {jumelage.Etudiant.NomComplet} chez {jumelage.Offre.Entreprise.Nom} ?"))
            {
                return;
            }

            ResultatOperation resultat = _serviceJumelage.Annuler(jumelage);
            if (resultat.EstReussie)
            {
                JumelagesDeLOffre.Remove(jumelage);
            }
            else
            {
                _dialogue.AfficherErreur(string.Join(Environment.NewLine, resultat.Erreurs));
            }
        }
    }
}

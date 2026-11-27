using System.Collections;
using System.ComponentModel;
using Jumelo.Utils;

namespace Jumelo.ViewModel
{
    public abstract class BaseViewModel : ObservableObject, INotifyDataErrorInfo
    {
        private readonly Dictionary<string, List<string>> _erreursParPropriete = new();

        public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

        public bool HasErrors => _erreursParPropriete.Count > 0;

        public string MessagesErreur => string.Join(Environment.NewLine, _erreursParPropriete.Values.SelectMany(erreurs => erreurs));

        public IEnumerable GetErrors(string? nomPropriete)
        {
            if (nomPropriete is not null && _erreursParPropriete.TryGetValue(nomPropriete, out List<string>? erreurs))
            {
                return erreurs;
            }

            return Enumerable.Empty<string>();
        }

        protected void AjouterErreur(string nomPropriete, string erreur)
        {
            if (!_erreursParPropriete.TryGetValue(nomPropriete, out List<string>? erreurs))
            {
                erreurs = new List<string>();
                _erreursParPropriete[nomPropriete] = erreurs;
            }

            if (!erreurs.Contains(erreur))
            {
                erreurs.Add(erreur);
                NotifierChangementErreurs(nomPropriete);
            }
        }

        protected void EffacerErreurs(string nomPropriete)
        {
            if (_erreursParPropriete.Remove(nomPropriete))
            {
                NotifierChangementErreurs(nomPropriete);
            }
        }

        private void NotifierChangementErreurs(string nomPropriete)
        {
            ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(nomPropriete));
            OnPropertyChanged(nameof(HasErrors));
            OnPropertyChanged(nameof(MessagesErreur));
        }
    }
}

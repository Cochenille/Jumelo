using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Jumelo.Utils
{
    public abstract class ObservableObject : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? nomPropriete = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nomPropriete));
        }

        protected bool DefinirPropriete<T>(ref T champ, T valeur, [CallerMemberName] string? nomPropriete = null)
        {
            if (EqualityComparer<T>.Default.Equals(champ, valeur))
            {
                return false;
            }

            champ = valeur;
            OnPropertyChanged(nomPropriete);
            return true;
        }
    }
}

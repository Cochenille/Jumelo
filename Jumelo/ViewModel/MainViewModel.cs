using System.Windows.Input;
using Jumelo.Utils;
using Jumelo.Utils.Commands;
using Jumelo.Utils.Services.Interfaces;

namespace Jumelo.ViewModel
{
    public class MainViewModel : ObservableObject
    {
        public MainViewModel(INavigationService navigation)
        {
            Navigation = navigation;
            NaviguerVersJumelageCommand = CommandeNavigation<JumelageViewModel>();
            NaviguerVersOffresCommand = CommandeNavigation<OffresViewModel>();
            NaviguerVersTableauDeBordCommand = CommandeNavigation<TableauDeBordViewModel>();
        }

        public INavigationService Navigation { get; }

        public ICommand NaviguerVersJumelageCommand { get; }

        public ICommand NaviguerVersOffresCommand { get; }

        public ICommand NaviguerVersTableauDeBordCommand { get; }

        private RelayCommand CommandeNavigation<TViewModel>() where TViewModel : BaseViewModel
        {
            return new RelayCommand(Navigation.NaviguerVers<TViewModel>);
        }
    }
}

using Jumelo.Utils.Services.Interfaces;
using Jumelo.ViewModel;

namespace Jumelo.Utils.Services
{
    public class NavigationService : ObservableObject, INavigationService
    {
        private readonly Func<Type, BaseViewModel> _fabriqueViewModels;
        private BaseViewModel? _vueCourante;

        public NavigationService(Func<Type, BaseViewModel> fabriqueViewModels)
        {
            _fabriqueViewModels = fabriqueViewModels;
        }

        public BaseViewModel? VueCourante
        {
            get => _vueCourante;
            private set => DefinirPropriete(ref _vueCourante, value);
        }

        public void NaviguerVers<TViewModel>() where TViewModel : BaseViewModel
        {
            VueCourante = _fabriqueViewModels(typeof(TViewModel));
        }
    }
}

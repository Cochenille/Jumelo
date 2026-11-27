using System.ComponentModel;
using Jumelo.ViewModel;

namespace Jumelo.Utils.Services.Interfaces
{
    public interface INavigationService : INotifyPropertyChanged
    {
        BaseViewModel? VueCourante { get; }

        void NaviguerVers<TViewModel>() where TViewModel : BaseViewModel;
    }
}

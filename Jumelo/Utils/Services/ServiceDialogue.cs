using System.Windows;
using Jumelo.Utils.Services.Interfaces;

namespace Jumelo.Utils.Services
{
    public class ServiceDialogue : IServiceDialogue
    {
        private const string TitreFenetre = "Jumelo";

        public bool Confirmer(string question)
        {
            return MessageBox.Show(question, TitreFenetre, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
        }

        public void AfficherErreur(string message)
        {
            MessageBox.Show(message, TitreFenetre, MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}

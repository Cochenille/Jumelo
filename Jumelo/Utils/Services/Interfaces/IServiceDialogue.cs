namespace Jumelo.Utils.Services.Interfaces
{
    /// <summary>Isole les boîtes de dialogue de WPF pour que les ViewModels restent testables.</summary>
    public interface IServiceDialogue
    {
        bool Confirmer(string question);

        void AfficherErreur(string message);
    }
}

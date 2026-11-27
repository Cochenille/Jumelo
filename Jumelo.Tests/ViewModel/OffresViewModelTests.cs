using Jumelo.Model;
using Jumelo.Model.Interfaces;
using Jumelo.Model.Jumelages;
using Jumelo.Utils.Services.Interfaces;
using Jumelo.ViewModel;

namespace Jumelo.Tests.ViewModel
{
    public class OffresViewModelTests
    {
        private readonly Mock<IOffreDAL> _offreDAL = new();
        private readonly Mock<IServiceJumelage> _serviceJumelage = new();
        private readonly Mock<IServiceDialogue> _dialogue = new();
        private readonly Offre _offre = FabriqueDonnees.Offre();
        private readonly Jumelage _jumelage;
        private readonly OffresViewModel _viewModel;

        public OffresViewModelTests()
        {
            _jumelage = FabriqueDonnees.Jumeler(FabriqueDonnees.Etudiant(), _offre);
            _offreDAL.Setup(dal => dal.ObtenirToutes()).Returns(new[] { _offre });
            _dialogue.Setup(dialogue => dialogue.Confirmer(It.IsAny<string>())).Returns(true);
            _viewModel = new OffresViewModel(_offreDAL.Object, _serviceJumelage.Object, _dialogue.Object);
        }

        [Fact]
        public void OffreSelectionnee_ChargeSeulementLesJumelagesActifs()
        {
            FabriqueDonnees.Jumeler(new Etudiant { Id = 2, Prenom = "Amina", Nom = "Diallo" }, _offre).EstAnnule = true;

            _viewModel.OffreSelectionnee = _offre;

            Assert.Equal(new[] { _jumelage }, _viewModel.JumelagesDeLOffre);
        }

        [Fact]
        public void AnnulerCommand_SansJumelageSelectionne_NePeutPasSExecuter()
        {
            _viewModel.OffreSelectionnee = _offre;

            Assert.False(_viewModel.AnnulerCommand.CanExecute(null));
        }

        [Fact]
        public void Annuler_Reussite_RetireLeJumelageDeLaListe()
        {
            _serviceJumelage.Setup(service => service.Annuler(_jumelage)).Returns(ResultatOperation.Reussite());
            SelectionnerLeJumelage();

            _viewModel.AnnulerCommand.Execute(null);

            Assert.Empty(_viewModel.JumelagesDeLOffre);
        }

        [Fact]
        public void Annuler_NonConfirme_NAnnulePas()
        {
            _dialogue.Setup(dialogue => dialogue.Confirmer(It.IsAny<string>())).Returns(false);
            SelectionnerLeJumelage();

            _viewModel.AnnulerCommand.Execute(null);

            _serviceJumelage.Verify(service => service.Annuler(It.IsAny<Jumelage>()), Times.Never);
        }

        [Fact]
        public void Annuler_Refus_AfficheLeMotif()
        {
            _serviceJumelage.Setup(service => service.Annuler(_jumelage))
                            .Returns(ResultatOperation.Echec("Les stages sont commencés : un jumelage ne peut plus être annulé."));
            SelectionnerLeJumelage();

            _viewModel.AnnulerCommand.Execute(null);

            _dialogue.Verify(dialogue => dialogue.AfficherErreur("Les stages sont commencés : un jumelage ne peut plus être annulé."), Times.Once);
            Assert.Single(_viewModel.JumelagesDeLOffre);
        }

        private void SelectionnerLeJumelage()
        {
            _viewModel.OffreSelectionnee = _offre;
            _viewModel.JumelageSelectionne = _jumelage;
        }
    }
}

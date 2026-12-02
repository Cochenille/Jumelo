using Jumelo.Model;
using Jumelo.Model.Interfaces;
using Jumelo.Model.Jumelages;
using Jumelo.ViewModel;

namespace Jumelo.Tests.ViewModel
{
    public class JumelageViewModelTests
    {
        private readonly Mock<IEtudiantDAL> _etudiantDAL = new();
        private readonly Mock<IOffreDAL> _offreDAL = new();
        private readonly Mock<IServiceJumelage> _serviceJumelage = new();
        private readonly Etudiant _etudiant = FabriqueDonnees.Etudiant();
        private readonly Offre _offre = FabriqueDonnees.Offre();
        private readonly JumelageViewModel _viewModel;

        public JumelageViewModelTests()
        {
            _etudiantDAL.Setup(dal => dal.ObtenirSansStage()).Returns(new[] { _etudiant });
            _offreDAL.Setup(dal => dal.ObtenirToutes()).Returns(new[] { _offre });
            _viewModel = new JumelageViewModel(_etudiantDAL.Object, _offreDAL.Object, _serviceJumelage.Object);
        }

        [Fact]
        public void Constructeur_ChargeLesEtudiantsSansStageEtLesOffres()
        {
            Assert.Equal(new[] { _etudiant }, _viewModel.EtudiantsSansStage);
            Assert.Equal(new[] { _offre }, _viewModel.Offres);
        }

        [Fact]
        public void JumelerCommand_SansOffreSelectionnee_NePeutPasSExecuter()
        {
            _viewModel.EtudiantSelectionne = _etudiant;

            Assert.False(_viewModel.JumelerCommand.CanExecute(null));
        }

        [Fact]
        public void JumelerCommand_EtudiantEtOffreSelectionnes_PeutSExecuter()
        {
            Selectionner();

            Assert.True(_viewModel.JumelerCommand.CanExecute(null));
        }

        [Fact]
        public void Jumeler_Reussite_RetireLEtudiantEtConfirme()
        {
            SimulerResultat(ResultatOperation.Reussite());
            Selectionner();

            _viewModel.JumelerCommand.Execute(null);

            Assert.Empty(_viewModel.EtudiantsSansStage);
            Assert.Single(_viewModel.Offres);
            Assert.Equal("Léa Morin fera son stage chez Logiciels Dumont (Développement .NET).", _viewModel.MessageConfirmation);
        }

        [Fact]
        public void Jumeler_Refus_AfficheLesMotifsEtGardeLEtudiant()
        {
            SimulerResultat(ResultatOperation.Echec("Le stage se déroule en anglais."));
            Selectionner();

            _viewModel.JumelerCommand.Execute(null);

            Assert.Equal(new[] { "Le stage se déroule en anglais." }, _viewModel.MotifsRefus);
            Assert.Single(_viewModel.EtudiantsSansStage);
            Assert.Empty(_viewModel.MessageConfirmation);
        }

        [Fact]
        public void OffreSelectionnee_ChangeApresUnRefus_EffaceLesMotifs()
        {
            SimulerResultat(ResultatOperation.Echec("Le stage se déroule en anglais."));
            Selectionner();
            _viewModel.JumelerCommand.Execute(null);

            _viewModel.OffreSelectionnee = null;

            Assert.Empty(_viewModel.MotifsRefus);
        }

        private void Selectionner()
        {
            _viewModel.EtudiantSelectionne = _etudiant;
            _viewModel.OffreSelectionnee = _offre;
        }

        private void SimulerResultat(ResultatOperation resultat)
        {
            _serviceJumelage.Setup(service => service.Jumeler(_etudiant, _offre)).Returns(resultat);
        }
    }
}

using System.Globalization;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Threading;
using Jumelo.Data;
using Jumelo.Model;
using Jumelo.Model.DAL;
using Jumelo.Model.Interfaces;
using Jumelo.Model.Jumelages;
using Jumelo.Utils.Services;
using Jumelo.Utils.Services.Interfaces;
using Jumelo.View;
using Jumelo.ViewModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Jumelo
{
    public partial class App : Application
    {
        private const string MessageErreurInattendue =
            "Une erreur inattendue est survenue. L'opération n'a pas pu être terminée, mais vous pouvez continuer à utiliser Jumelo.";

        private static readonly CultureInfo CultureQuebecoise = new("fr-CA");

        private readonly ConfigurationApplication _configuration = ConfigurationApplication.Charger();
        private readonly ServiceProvider _fournisseurServices;

        public App()
        {
            var services = new ServiceCollection();
            AjouterAccesAuxDonnees(services);
            AjouterServicesDuModele(services);
            AjouterServicesDeLInterface(services);
            AjouterViewModels(services);
            _fournisseurServices = services.BuildServiceProvider();
            DispatcherUnhandledException += GererErreurInattendue;
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            UtiliserLaCultureQuebecoise();
            InitialiserBaseDeDonnees();
            AfficherFenetrePrincipale();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _fournisseurServices.Dispose();
            base.OnExit(e);
        }

        private void AjouterAccesAuxDonnees(IServiceCollection services)
        {
            // Application de bureau à une seule fenêtre : un seul contexte pour toute la durée de l'application.
            services.AddDbContext<JumeloDbContext>(options => options.UseSqlite(_configuration.ChaineDeConnexion),
                                                   ServiceLifetime.Singleton, ServiceLifetime.Singleton);

            services.AddSingleton<IEtudiantDAL, EtudiantDAL>();
            services.AddSingleton<IOffreDAL, OffreDAL>();
            services.AddSingleton<IJumelageDAL, JumelageDAL>();
        }

        private static void AjouterServicesDuModele(IServiceCollection services)
        {
            services.AddSingleton<IVerificateurCompatibilite, VerificateurCompatibilite>();
            services.AddSingleton<IServiceJumelage, ServiceJumelage>();
        }

        private static void AjouterServicesDeLInterface(IServiceCollection services)
        {
            services.AddSingleton<IHorloge, HorlogeSysteme>();
            services.AddSingleton<IServiceDialogue, ServiceDialogue>();
            services.AddSingleton<INavigationService, NavigationService>();
            services.AddSingleton<Func<Type, BaseViewModel>>(fournisseur =>
                typeViewModel => (BaseViewModel)fournisseur.GetRequiredService(typeViewModel));
        }

        private static void AjouterViewModels(IServiceCollection services)
        {
            services.AddSingleton<MainViewModel>();
            services.AddTransient<JumelageViewModel>();
            services.AddTransient<OffresViewModel>();
            services.AddTransient<TableauDeBordViewModel>();
        }

        private static void UtiliserLaCultureQuebecoise()
        {
            CultureInfo.DefaultThreadCurrentCulture = CultureQuebecoise;
            CultureInfo.DefaultThreadCurrentUICulture = CultureQuebecoise;
            Thread.CurrentThread.CurrentCulture = CultureQuebecoise;
            Thread.CurrentThread.CurrentUICulture = CultureQuebecoise;
            FrameworkElement.LanguageProperty.OverrideMetadata(typeof(FrameworkElement),
                new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(CultureQuebecoise.IetfLanguageTag)));
        }

        private void InitialiserBaseDeDonnees()
        {
            var contexte = _fournisseurServices.GetRequiredService<JumeloDbContext>();
            if (contexte.Database.EnsureCreated())
            {
                DonneesDeDepart.Ajouter(contexte, DateTime.Today);
            }
        }

        private void AfficherFenetrePrincipale()
        {
            _fournisseurServices.GetRequiredService<INavigationService>().NaviguerVers<JumelageViewModel>();

            var fenetrePrincipale = new MainWindow
            {
                DataContext = _fournisseurServices.GetRequiredService<MainViewModel>()
            };
            fenetrePrincipale.Show();
        }

        private void GererErreurInattendue(object emetteur, DispatcherUnhandledExceptionEventArgs e)
        {
            _fournisseurServices.GetRequiredService<IServiceDialogue>().AfficherErreur(MessageErreurInattendue);
            e.Handled = true;
        }
    }
}

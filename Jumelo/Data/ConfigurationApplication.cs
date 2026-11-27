using System.IO;
using Microsoft.Extensions.Configuration;

namespace Jumelo.Data
{
    /// <summary>
    /// Emplacement de la base lu dans appsettings.json ; les variables d'environnement (%APPDATA%) y sont développées.
    /// Le fichier est intégré à l'exécutable, et un appsettings.json placé à côté de l'exe le remplace.
    /// </summary>
    public class ConfigurationApplication
    {
        private const string FichierConfiguration = "appsettings.json";

        private ConfigurationApplication(string fichierBaseDeDonnees)
        {
            FichierBaseDeDonnees = fichierBaseDeDonnees;
        }

        public string FichierBaseDeDonnees { get; }

        public string ChaineDeConnexion => $"Data Source={FichierBaseDeDonnees}";

        public static ConfigurationApplication Charger()
        {
            using Stream valeursParDefaut = typeof(ConfigurationApplication).Assembly.GetManifestResourceStream(FichierConfiguration)
                ?? throw new InvalidOperationException($"{FichierConfiguration} n'est pas intégré à l'exécutable.");
            IConfiguration configuration = new ConfigurationBuilder()
                .AddJsonStream(valeursParDefaut)
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile(FichierConfiguration, optional: true)
                .Build();

            return new ConfigurationApplication(LireChemin(configuration, "BaseDeDonnees:Fichier"));
        }

        private static string LireChemin(IConfiguration configuration, string cle)
        {
            string valeur = configuration[cle]
                ?? throw new InvalidOperationException($"La clé « {cle} » est absente de {FichierConfiguration}.");
            string chemin = Environment.ExpandEnvironmentVariables(valeur);
            Directory.CreateDirectory(Path.GetDirectoryName(chemin)!);
            return chemin;
        }
    }
}

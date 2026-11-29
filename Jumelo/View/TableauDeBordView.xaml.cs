using System.Windows.Controls;
using Jumelo.Model;
using Jumelo.ViewModel;

namespace Jumelo.View
{
    public partial class TableauDeBordView : UserControl
    {
        public TableauDeBordView()
        {
            InitializeComponent();
            Loaded += (_, _) => Calculer();
        }

        private void Calculer()
        {
            if (DataContext is not TableauDeBordViewModel vm)
            {
                return;
            }

            var etudiants = vm.Etudiants;
            int nb = etudiants.Count;
            int jumeles = etudiants.Count(e => e.Jumelages.Any(j => !j.EstAnnule));
            Total.Text = jumeles + " finissants jumelés sur " + nb + " (" + (nb == 0 ? 0 : jumeles * 100 / nb) + " %)";

            var dev = etudiants.Where(e => e.Profil == Profil.DeveloppementApplications).ToList();
            var res = etudiants.Where(e => e.Profil == Profil.ReseauxEtSecurite).ToList();
            ParProfil.Text = "Développement d'applications : " + dev.Count(e => e.Jumelages.Any(j => !j.EstAnnule)) + " / " + dev.Count
                         + "     Réseaux et sécurité : " + res.Count(e => e.Jumelages.Any(j => !j.EstAnnule)) + " / " + res.Count;

            SansStage.ItemsSource = etudiants.Where(e => !e.Jumelages.Any(j => !j.EstAnnule))
                                             .Select(e => e.Prenom + " " + e.Nom + " (" + e.Moyenne + " %)")
                                             .ToList();

            OffresOuvertes.ItemsSource = vm.Offres.Where(o => o.NombrePlaces - o.Jumelages.Count(j => !j.EstAnnule) > 0)
                                                  .Select(o => o.Entreprise.Nom + " – " + o.Titre + " : "
                                                             + (o.NombrePlaces - o.Jumelages.Count(j => !j.EstAnnule)) + " place(s)")
                                                  .ToList();
        }
    }
}

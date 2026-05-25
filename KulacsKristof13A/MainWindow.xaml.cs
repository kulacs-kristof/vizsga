using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace KulacsKristof13A
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        KulacsKristof13AContext context = new KulacsKristof13AContext();
        List<Mountain> mountains = new List<Mountain>();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            mountains = context.Set<Mountain>().ToList();
            dgMountain.ItemsSource = mountains;
        }

        private void dgMountains_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var mountain = dgMountain.SelectedItem as Mountain;
            if (mountain != null)
            {
                cboPlace.ItemsSource = context.Set<Category>().ToList();
            }
        }

        private void btnNewMountain_Click(object sender, RoutedEventArgs e)
        {
            grpMountainDetails.IsEnabled = true;
            btnNewMountain.IsEnabled = false;
            btnDeleteMountain.IsEnabled = false;
            btnModifyMountain.IsEnabled = false;
            dgMountain.IsEnabled = false;
            grpMountainDetails.DataContext = new Mountain();
        }

        private void btnDeleteMountain_Click(object sender, RoutedEventArgs e)
        {
            var mountain = (Mountain)((Button)sender).Tag;
            if (mountain != null)
            {
                var msg = $"Biztosan törölni szeretné a(z) {mountain.Start} túrát?";
                if (MessageBox.Show(msg, "Túra törlése", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    try
                    {
                        context.Set<Mountain>().Remove(mountain);
                        context.SaveChanges();

                        mountains.Remove(mountain);
                        dgMountain.Items.Refresh();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
        }

        private void btnModifyMountain_Click(object sender, RoutedEventArgs e)
        {
            grpMountainDetails.IsEnabled = true;
            btnNewMountain.IsEnabled = false;
            btnDeleteMountain.IsEnabled = false;
            btnModifyMountain.IsEnabled = false;
            dgMountain.IsEnabled = false;
            var car = (Mountain)((Button)sender).Tag;
            if (car != null)
            {
                btnNewMountain_Click(null!, null!);
                grpMountainDetails.DataContext = car;
            }
        }

        private void btnSaveMountain_Click(object sender, RoutedEventArgs e)
        {
            grpMountainDetails.IsEnabled = false;
            lblErrorMessage.Content = "";

            Mountain mountain = (Mountain)grpMountainDetails.DataContext;
            var errorMsg = "";
            if (string.IsNullOrEmpty(mountain.Place))
            {
                errorMsg += "A hegy kiválasztása kötelező!\n";
            }
            if (string.IsNullOrEmpty(mountain.Start))
            {
                errorMsg += "A kiindulási pont megadása kötelező!\n";
            }
            if (string.IsNullOrEmpty(mountain.End))
            {
                errorMsg += "A megérkezési pont megadása kötelező!\n";
            }
            if (mountain.Lenght !> 0)
            {
                errorMsg += "A távolság értéke hibás!\n";
            }
            if (mountain.Ascent !>= 0)
            {
                errorMsg += "A szintkülönbség értéke hibás!\n";
            }
            if (mountain.Difficulty == null)
            {
                errorMsg += "A nehézségi szint megadása kötelező!\n";
            }

            lblErrorMessage.Content = errorMsg;

            try
            {
                if (mountain.Id == 0)
                {
                    context.Set<Mountain>().Add(mountain);
                    context.SaveChanges();
                    mountains.Add(mountain);
                }
                else
                {
                    context.Entry(mountain).State = EntityState.Modified;
                    context.SaveChanges();
                }
                dgMountain.Items.Refresh();
                btnCancelMountain_Click(null!, null!);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            btnNewMountain.IsEnabled = true;
            btnDeleteMountain.IsEnabled = true;
            btnModifyMountain.IsEnabled = true;
            dgMountain.IsEnabled = true;
        }

        private void btnCancelMountain_Click(object sender, RoutedEventArgs e)
        {
            grpMountainDetails.IsEnabled = false;

            Mountain car = (Mountain)grpMountainDetails.DataContext;
            if (car.Id != 0)
            {
                context.Entry(car).State = EntityState.Unchanged;
                dgMountain.Items.Refresh();
            }

            btnNewMountain.IsEnabled = true;
            btnDeleteMountain.IsEnabled = true;
            btnModifyMountain.IsEnabled = true;
            dgMountain.IsEnabled = true;
        }
    }
}
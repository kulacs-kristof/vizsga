using Eszaki_kozephegyseg_kilatoi_GUI.Models;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Utilities.Encoders;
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

namespace Eszaki_kozephegyseg_kilatoi_GUI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private AppDbContext dbContext = new AppDbContext();
        List<Viewpoint> viewpoints = new List<Viewpoint>();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            viewpoints = dbContext.Viewpoints.Include(v => v.LocationNavigation).OrderByDescending(f=> f.Height).ToList();
            grdKilatok.ItemsSource = viewpoints;

            lstHegyseg.ItemsSource = dbContext.Locations.ToList();
        }

        private void lstHegyseg_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedLocation = lstHegyseg.SelectedItem as Location;
            var filteredLocation = viewpoints.Where(f=>f.Location == selectedLocation.Id).ToList();
            grdKilatok.ItemsSource = filteredLocation;
        }

        private void grdKilatok_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedLocation = grdKilatok.SelectedItem as Viewpoint;

            desc.Text = selectedLocation.Description;
            imgKilato.Source = new BitmapImage(
        new Uri(selectedLocation.ImageUrl)
      ); ;
        }
    }
}
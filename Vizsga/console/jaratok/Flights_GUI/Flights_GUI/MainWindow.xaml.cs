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

namespace Flights_GUI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        AppDbContext dbContext = new AppDbContext();
        List<Flight> flights = new List<Flight>();
        List<Airline> airlines = new List<Airline>();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadData();

            LoadCombo();
        }

        private void LoadData()
        {
            flights = dbContext.Flights.Include(f => f.Airline).ToList();
            grdFlights.ItemsSource = flights;
        }

        private void LoadCombo()
        {
            airlines = dbContext.Airlines.ToList();
            airlines.Insert(0, new Airline
            {
                Id = 0,
                Name = ""
            });

            cmbAirline.ItemsSource = airlines;
            cmbAirline.SelectedIndex = 0;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string destination = txtbDest.Text.Trim().ToLower();

            int selectedAirlineId = (int)cmbAirline.SelectedValue;

            var query = dbContext.Flights.Include(f => f.Airline).AsQueryable();

            if (!string.IsNullOrWhiteSpace(destination))
            {
                query = query.Where(f => f.Destination.ToLower().Contains(destination));
            }

            if (selectedAirlineId != 0)
            {
                query = query.Where(f => f.AirlineId == selectedAirlineId);
            }

            grdFlights.ItemsSource = query.ToList();
        }
    }
}
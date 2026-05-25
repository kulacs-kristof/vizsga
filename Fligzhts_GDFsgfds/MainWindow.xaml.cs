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

namespace Fligzhts_GDFsgfds
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        flightsContext context = new flightsContext();
        List<Flight> flights = new List<Flight>();
        List<Airline> airlines = new List<Airline>();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            flights = context.Flights.Include(x => x.Airline).ToList();
            dg_jaratok.ItemsSource = flights;

            airlines = context.Airlines.ToList();
            airlines.Insert(0, new Airline
            {
                Id = 0,
                Name = ""
            });
            cb_legitarsasag.ItemsSource = airlines;
        }

        private void btn_kereses_Click(object sender, RoutedEventArgs e)
        {
            var szoveg = tb_celallomas.Text.ToLower();
            var selected = cb_legitarsasag.SelectedItem as Airline;

            var szurt = flights.Where(f => f.Destination.ToLower().Contains(szoveg) && (selected == null || selected.Id == 0 || f.AirlineId == selected.Id)).ToList();
            dg_jaratok.ItemsSource = szurt;
        }
    }
}
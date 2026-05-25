using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Konferencia
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        ConfcenterContext context = new ConfcenterContext();
        List<Session> confs = new List<Session>();
        List<Room> rooms = new List<Room>();
        public MainWindow()
        {
            InitializeComponent();
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {

            confs = context.Set<Session>()
                          .Include(c => c.Room)
                          .Include(c => c.Tickets)
                          .ToList();
            Esemenyek_DataGrid.ItemsSource = confs;

            rooms = context.Rooms.ToList();
            Termek_DataGrid.ItemsSource = rooms;
        }

        private void Esemenyek_Add(object sender, RoutedEventArgs e)
        {
            Window esemenyAdd = new EsemenyAdd(null);
            esemenyAdd.ShowDialog();
        }

        private void Termek_Add(object sender, RoutedEventArgs e)
        {
            gbTerem.Visibility = Visibility.Visible;
            Termek_DataGrid.DataContext = new Room();
        }
        private void Esemeny_Modify(object sender, RoutedEventArgs e)
        {

        }
        private void Esemeny_Delete(object sender, RoutedEventArgs e)
        {
            var sess = (Session)((Button)sender).Tag;
            if (sess != null)
            {
                var msg = $"Biztosan törölni törölni szeretné a kijelölt előadást?";
                if (MessageBox.Show(msg, "Megerősítés", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    try
                    {
                        context.Set<Session>().Remove(sess);
                        context.SaveChanges();

                        confs.Remove(sess);
                        Termek_DataGrid.Items.Refresh();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
        }
        private void Terem_Modify(object sender, RoutedEventArgs e)
        {
            var room = (Room)((Button)sender).Tag;
            if (room != null)
            {
                Termek_Add(null!, null!);
                Termek_DataGrid.DataContext = room;
                txtName.Text = room.Name;
                txtCapacity.Text = room.Capacity.ToString();
            }

        }
        private void Terem_Delete(object sender, RoutedEventArgs e)
        {
            var room = (Room)((Button)sender).Tag;
            if (room != null)
            {
                var msg = $"Biztosan törölni kívánja a(z) {room.Name} nevű előadót?";
                if (MessageBox.Show(msg, "Megerősítés", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    try
                    {
                        context.Set<Room>().Remove(room);
                        context.SaveChanges();

                        rooms.Remove(room);
                        Termek_DataGrid.Items.Refresh();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
        }

        private void Button_Resztvevo_Cancel_Click(object sender, RoutedEventArgs e)
        {
            gbTerem.Visibility = Visibility.Hidden;
            txtName.Text = "";
            txtCapacity.Text = "";
        }

        private void Button_Resztvevo_Save_Click(object sender, RoutedEventArgs e)
        {
            var room = (Room)Termek_DataGrid.DataContext;


            try
            {
                context.Set<Room>().Add(room);
                context.SaveChanges();
                rooms.Add(room);


                gbTerem.Visibility = Visibility.Hidden;
                txtName.Text = "";
                txtCapacity.Text = "";
                Termek_DataGrid.Items.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            
        }

    }
}
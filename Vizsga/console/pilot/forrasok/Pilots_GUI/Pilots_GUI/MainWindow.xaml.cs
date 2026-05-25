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

namespace Pilots_GUI;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private AppDbContext dbContext = new AppDbContext();
    List<Pilot> pilots = new List<Pilot>();
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        pilots = dbContext.Pilots.ToList();
        grdPilot.ItemsSource = pilots;

        cmbGender.ItemsSource = new List<string> { "F", "M"};
    }

    private void btnSave_Click(object sender, RoutedEventArgs e)
    {
        string name = txtbName.Text.Trim();
        string nation = txtbNation.Text.Trim();
        string gender = cmbGender.SelectedItem as string;
        DateTime? birth = datepBirth.SelectedDate;

        if (string.IsNullOrWhiteSpace(name))
        {
            MessageBox.Show("A név kitöltése kötelező!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        if (string.IsNullOrWhiteSpace(gender))
        {
            MessageBox.Show("A nem megadása kötelező!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        if (!birth.HasValue)
        {
            MessageBox.Show("A születési dátum kötelező!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        if (birth.Value >= DateTime.Today)
        {
            MessageBox.Show("A születési dátum csak mai napnál korábbi lehet!", "Hiba", MessageBoxButton.OK,
                MessageBoxImage.Error);
            return;
        }

        if (string.IsNullOrWhiteSpace(nation))
        {
            MessageBox.Show("A nemzetiség megadása kötelező!" ,"Hiba", MessageBoxButton.OK,
                MessageBoxImage.Error);
            return;
        }

        Pilot newPilot = new Pilot
        {
            Name = name,
            Gender = gender,
            Birthdate = birth.Value,
            Nation = nation
        };

        dbContext.Pilots.Add(newPilot);
        dbContext.SaveChanges();

        pilots = dbContext.Pilots.ToList();
        grdPilot.ItemsSource = pilots;

        txtbName.Clear();
        txtbNation.Clear();
        cmbGender.SelectedItem = null;
        datepBirth.SelectedDate = null;
    }

    private void btnDelete_Click(object sender, RoutedEventArgs e)
    {
        Pilot selectedPilot = grdPilot.SelectedItem as Pilot;

        if (selectedPilot == null)
        {
            MessageBox.Show(
                "Nincs kijelölt pilóta!",
                "Hiba",
                MessageBoxButton.OK,
                MessageBoxImage.Error
            );
            return;
        }

        MessageBoxResult result = MessageBox.Show(
            $"Biztosan törölni szeretnéd: {selectedPilot.Name}?",
            "Törlés megerősítése",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning
        );

        if (result == MessageBoxResult.Yes)
        {
            dbContext.Pilots.Remove(selectedPilot);
            dbContext.SaveChanges();

            pilots.Remove(selectedPilot);

            MessageBox.Show(
                "Pilóta törölve!",
                "Siker",
                MessageBoxButton.OK,
                MessageBoxImage.Information
            );
        }
    }
}
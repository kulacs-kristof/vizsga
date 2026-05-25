using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Xml.Linq;

namespace Settlements_GUI
{
    /// <summary>
    /// Interaction logic for NewSettlementWindow.xaml
    /// </summary>
    public partial class NewSettlementWindow : Window
    {
        private AppDbContext dbContext = new AppDbContext();
        List<County> megye = new List<County>();
        public NewSettlementWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            ClearFields();
            megye = dbContext.Counties.ToList();
            cmbMegye.ItemsSource = megye;
        }

        private void ClearFields()
        {
            txtbNev.Clear();
            txtbRegio.Clear();
            txtbNepesseg.Clear();
            txtbTerulet.Clear();
            cmbMegye.SelectedItem = null;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            string nev = txtbNev.Text.Trim();
            string regio = txtbRegio.Text.Trim();
            string nepessegText = txtbNepesseg.Text.Trim();
            string teruletText = txtbTerulet.Text.Trim();
            County megye = cmbMegye.SelectedItem as County;

            if (string.IsNullOrWhiteSpace(nev))
            {
                MessageBox.Show("A név megadása kötelező!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (megye == null)
            {
                MessageBox.Show("A megye kiválasztása kötelező!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(regio))
            {
                MessageBox.Show("A régió megadása kötelező!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (!int.TryParse(nepessegText, out int nepesseg) || nepesseg <= 0)
            {
                MessageBox.Show("A népesség kötelező és 0-nál nagyobb szám legyen!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (!int.TryParse(teruletText, out int terulet) || terulet <= 0)
            {
                MessageBox.Show("A terület kötelező és 0-nál nagyobb szám legyen!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            Settlement newSettlement = new Settlement
            {
                Name = nev,
                Region = regio,
                Population = nepesseg,
                Areasize = terulet,
                CountyId = megye.Id
            };

            dbContext.Settlements.Add(newSettlement);
            dbContext.SaveChanges();

            MessageBox.Show("Sikeres mentés!", "OK", MessageBoxButton.OK, MessageBoxImage.Information);

            this.Close();
        }
    }
}

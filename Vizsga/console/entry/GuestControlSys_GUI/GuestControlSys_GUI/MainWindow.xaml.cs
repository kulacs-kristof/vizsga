using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace GuestControlSys_GUI
{
    public partial class MainWindow : Window
    {
        private AppDbContext dbContext = new AppDbContext();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            grdGuest.ItemsSource = dbContext.Guests.ToList();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            string nev = txtbNev.Text.Trim();
            string kartyaszam = txtbKartya.Text.Trim();

            if (string.IsNullOrWhiteSpace(nev))
            {
                MessageBox.Show("A név megadása kötelező!", "Hiba!",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!IsValidCardNumber(kartyaszam))
            {
                MessageBox.Show("Hibás kártyaszám! (6 szám + 2 nagybetű)",
                    "Hiba!", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            Guest guest = new Guest
            {
                Name = nev,
                CardNum = kartyaszam,
                EnterDate = DateTime.Now
            };

            dbContext.Guests.Add(guest);
            dbContext.SaveChanges();

            LoadData();

            txtbNev.Clear();
            txtbKartya.Clear();
        }

        private bool IsValidCardNumber(string card)
        {
            if (card.Length != 8) return false;

            string numbers = card.Substring(0, 6);
            string letters = card.Substring(6, 2);

            return numbers.All(char.IsDigit)
                && letters.All(char.IsLetter)
                && letters.All(char.IsUpper);
        }

        private void btnLogOut_Click(object sender, RoutedEventArgs e)
        {
            var selectedGuest = grdGuest.SelectedItem as Guest;

            if(selectedGuest == null)
            {
                MessageBox.Show("Nincs kijelölt vendég!", "Hiba",
           MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBoxResult result = MessageBox.Show($"Biztosan törölni szeretné a {selectedGuest.Name} ({selectedGuest.CardNum}) nevű vendéget?", "Megerősítés", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                dbContext.Guests.Remove(selectedGuest);
                dbContext.SaveChanges();

                LoadData();
            }
        }
    }
}
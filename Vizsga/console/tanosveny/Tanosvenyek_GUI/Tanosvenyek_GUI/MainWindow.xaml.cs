using Microsoft.EntityFrameworkCore;
using System.Windows;
using System.Windows.Controls;
using Tanosvenyek_GUI.Models;
using System.Linq;

namespace Tanosvenyek_GUI
{
    public partial class MainWindow : Window
    {
        private AppDbContext dbContext = new AppDbContext();
        private List<Ut> utvonalak = new List<Ut>();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            utvonalak = dbContext.Uts.ToList();

            grdTanosveny.ItemsSource = utvonalak;

            cmbVaros.ItemsSource = dbContext.Telepules.ToList();
            cmbVaros.SelectedIndex = 0;
        }

        private void cmbVaros_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedTelepules = cmbVaros.SelectedItem as Telepule;

            if (selectedTelepules == null)
                return;

            var filtered = utvonalak
                .Where(u => u.Telepulesid == selectedTelepules.Id)
                .ToList();

            grdTanosveny.ItemsSource = filtered;
        }

        private void grdTanosveny_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selected = grdTanosveny.SelectedItem as Ut;

            if (selected == null)
                return;

            txtbIdo.Text = selected.Ido.ToString();
            txtbAllomas.Text = selected.Allomas.ToString();

            txtbVezetes.Text = selected.vezetes_szoveg;
        }
    }
}
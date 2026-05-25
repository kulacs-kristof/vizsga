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

namespace Settlements_GUI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private AppDbContext dbContext = new AppDbContext();
        List<Settlement> telepules = new List<Settlement>();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            telepules = dbContext.Settlements.Include(t=>t.County).OrderBy(t=>t.Id).ToList();
            grdTelepules.ItemsSource = telepules;
        }

        private void btnNew_Click(object sender, RoutedEventArgs e)
        {
            NewSettlementWindow win = new NewSettlementWindow();
            win.ShowDialog();

            telepules = dbContext.Settlements.Include(t => t.County).OrderBy(t => t.Id).ToList();
            grdTelepules.ItemsSource = telepules;
        }
    }
}
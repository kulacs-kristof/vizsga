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

namespace Kiosk
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<ProductModel> products = new List<ProductModel>();
        List<CartItemModel> cart = new List<CartItemModel>();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var jsonContent = System.IO.File.ReadAllText("etlap.json");
            products = Newtonsoft.Json.JsonConvert.DeserializeObject<List<ProductModel>>(jsonContent) ?? new List<ProductModel>();
            icProductList.ItemsSource = products;
        }

        private void btnAddToCart_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            var item = cart.FirstOrDefault(c => c.Name == btn.Tag.ToString());
            if (item == null)
            {
                var product = products.First(p => p.Name == btn.Tag.ToString());
                cart.Add(new CartItemModel()
                {
                    Name = product.Name,
                    Picture_Url = product.Picture_Url,
                    Price = product.Price,
                    Count = 1
                });
            }
            else
            {
                item.Count++;
            }

            icCart.ItemsSource = cart;
            icCart.Items.Refresh();

            lblSummary.Content = $"Összesen {cart.Sum(c => c.Count * c.Price)} Ft";
        }

        private void btnOrder_Click(object sender, RoutedEventArgs e)
        {
            if (cart.Count > 0)
            {
                var fileName = $"order {DateTime.Now:yyyy-MM-dd hhmmss}.json";
                var jsonContent = Newtonsoft.Json.JsonConvert.SerializeObject(cart);
                System.IO.File.WriteAllText(fileName, jsonContent);

                cart.Clear();
                icCart.Items.Refresh();
                lblSummary.Content = "Összesen 0 Ft";
            }
        }

        private void btnPlus_Click(object sender, RoutedEventArgs e)
        {
            var btn = (Button)sender;
            var cartItem = (CartItemModel)btn.Tag;
            cartItem.Count++;
            icCart.Items.Refresh();
            lblSummary.Content = $"Összesen {cart.Sum(c => c.Count * c.Price)} Ft";
        }

        private void btnMínusz_Click(object sender, RoutedEventArgs e)
        {
            var btn = (Button)sender;
            var cartItem = (CartItemModel)btn.Tag;
            cartItem.Count--;
            if (cartItem.Count <= 0) 
            {
                cart.Remove(cartItem);
            }
            icCart.Items.Refresh();
            lblSummary.Content = $"Összesen {cart.Sum(c => c.Count * c.Price)} Ft";
        }
    }
}
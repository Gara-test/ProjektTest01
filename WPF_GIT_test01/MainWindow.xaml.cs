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
using WPF_GIT_test01.Data;
using WPF_GIT_test01.Models;

namespace WPF_GIT_test01
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

           using (var db = new ProductDbContext())
           {
                Product p = new Product()
                {
                    Productname = "Ásványvíz",
                    Price = 230
                };

                db.Products.Add(p);
                db.SaveChanges();
           }
        }
    }
}

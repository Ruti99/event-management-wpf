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
using System.Windows.Navigation;
using System.Windows.Shapes;
using Afgana.bl;
using Afgana.model;

namespace Afgana.UI
{
    /// <summary>
    /// Interaction logic for PageAtarRechishot.xaml
    /// </summary>
    public partial class PageAtarRechishot : Page
    {
        public PageAtarRechishot()
        {
            InitializeComponent();
            lst.ItemsSource = ServiceProduct.GetProduct().Where(x=> x.status);
           
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new PageAddProduct());
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if(lst.SelectedItem != null)
            {
                product product = lst.SelectedItem as product;
                NavigationService.Navigate(new PageAddProduct(product) );

            }
        }
    }
}

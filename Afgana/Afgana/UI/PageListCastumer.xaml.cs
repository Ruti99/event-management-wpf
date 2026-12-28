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
    /// Interaction logic for PageListCastumer.xaml
    /// </summary>
    public partial class PageListCastumer : Page
    {
        
        public PageListCastumer()
        {
            InitializeComponent();

            lst.ItemsSource = ServiceCastumer.GetCastumer().Where(x=>x.isCastumer==true && x.waitForApproval==true).ToList();

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new PageIshurLakochot());
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (lst.SelectedItem != null)
            {

                castumer castumer = lst.SelectedItem as castumer;
                castumer.waitForApproval = false;
                ServiceCastumer.Update();
                var messageBox = new CustomMessageBox("הלקוח הוסר מרשימת הלקוחות");
                messageBox.ShowDialog();
            }
        }
    }
}

using Afgana.model;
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

namespace Afgana.UI
{
    /// <summary>
    /// Interaction logic for PagePay.xaml
    /// </summary>
    public partial class PagePay : Page
    {
        castumer castumer;
        int c;
        string d;

        public PagePay(castumer castumer)
        {
            InitializeComponent();
            this.castumer = castumer;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            ClassAllStatic.myOrder.isSand = true;
            string[] arr = date.Text.Split('/');
            
            ClassAllStatic.myOrder.code = ServiceOrder.GetCode();
            
            if (Convert.ToInt32( arr[0]) > 0 && Convert.ToInt32(arr[1])> 0)
            ServiceOrder.Add(ClassAllStatic.myOrder);
           
            NavigationService.Navigate(new PageMafgunHome(castumer));
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (ServiceOrder.Add(ClassAllStatic.myOrder))
            {
                var messageBox = new CustomMessageBox("ההזמנה התקבלה ותשלח אליך בהקדם");
                messageBox.ShowDialog();
                
            }
            else
            {
                var messageBox = new CustomMessageBox("הייתה בעיה בהזמנה, אנא נסה שוב מאוחר יותר");
                messageBox.ShowDialog();
            }
        }
    }
}

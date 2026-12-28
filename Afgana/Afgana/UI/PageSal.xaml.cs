using Afgana.bl;
using Afgana.model;
using Afgana.UI.UC;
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

namespace Afgana.UI
{
    /// <summary>
    /// Interaction logic for PageSal.xaml
    /// </summary>
    public partial class PageSal : Page
    {
        
        castumer castumer;
        public PageSal(castumer castumer)
        {
            InitializeComponent();
            this.castumer = castumer;
            UCproductInOrder.UpdateTotalPrice += UpdateTotalPriceHandler; // Fixed: Removed parentheses to pass method reference  
            if (ClassAllStatic.myOrder == null)
            {
                var messageBox = new CustomMessageBox("אין מוצרים העגלה");
                messageBox.ShowDialog();
            }
            else
            {
                tbCart.Text =  "(" + (ClassAllStatic.myOrder.productInOrder.Count) + ")" + "עגלה" ;
                price.Text = ClassAllStatic.myOrder.finalPrice.ToString() + ".00";
                createWp();
            }
        }

        private void UpdateTotalPriceHandler()
        {
            if (ClassAllStatic.myOrder != null)
            {
                price.Text = ClassAllStatic.myOrder.finalPrice.ToString() + ".00";
                tbCart.Text = "(" + (ClassAllStatic.myOrder.productInOrder.Count) + ")" + "עגלה";
            }
            else
            {
                price.Text = "0.00";
                tbCart.Text = "(עגלה(0";
            }
        }

        private void createWp()
        {
            UCproductInOrder uCproductInOrder;
            foreach (productInOrder productInOrder in ClassAllStatic.myOrder.productInOrder.Where(x=>x.status))
            {
                uCproductInOrder = new UCproductInOrder(productInOrder);
                uCproductInOrder.HorizontalAlignment = HorizontalAlignment.Stretch;
                uCproductInOrder.Margin = new Thickness(3.5);
                uCproductInOrder.Width = double.NaN; // Set width to auto to stretch across the page
                stp.Children.Add(uCproductInOrder);
            }
           
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
           if(price.Text=="0.00")
            {
                var messageBox = new CustomMessageBox("אין מוצרים בעגלה");
                messageBox.ShowDialog();
                return;
            }
            else
            
            {if(price.Text!="0.00")
                {
                    double finalPrice =price.Text == "" ? 0 : Convert.ToDouble(price.Text);
                    ClassAllStatic.myOrder.isSand = true;
                    ClassAllStatic.myOrder.code = ServiceOrder.GetCode();
                    ClassAllStatic.myOrder.castumerId = castumer.Id;
                    ClassAllStatic.myOrder.date = DateTime.Now;
                    ClassAllStatic.myOrder.finalPrice = finalPrice;
                    NavigationService.Navigate(new PagePay(castumer));


                }
              
            }
            
        }
    }
}

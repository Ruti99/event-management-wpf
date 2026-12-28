using Afgana.bl;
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

namespace Afgana.UI.UC
{
    /// <summary>
    /// Interaction logic for UCproduct.xaml
    /// </summary>
    public partial class UCproduct : UserControl
    {
        productInOrder productInOrder;
        sectorProduct sectorproduct;
        
        int i = 0;
        public UCproduct(sectorProduct p)
        {
            InitializeComponent();
           
            
            sectorproduct = p;
            productInOrder = new productInOrder();
            productInOrder.status = true;
            tbprice.Text =  "" + " ₪" + sectorproduct.product.price.ToString();

            productInOrder.codeProduct = sectorproduct.productCode;
            this.DataContext = sectorproduct.product;
            img.Source = MyPicture.GetImage(sectorproduct.product.picture);
           
        }

        private void btp_Click(object sender, RoutedEventArgs e)
        {
            if (productInOrder.amount<10)
            {
                i++;
                tbp.Text = i.ToString();
                productInOrder.amount = int.Parse(i.ToString());

            }
        }

        private void btn_Click(object sender, RoutedEventArgs e)
        {
            if (productInOrder.amount>0)
            {
                i--;
                tbp.Text = i.ToString();
                productInOrder.amount = int.Parse(i.ToString());

            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (ClassAllStatic.myOrder.productInOrder.Count == 0)
            {
                productInOrder.code = ServiceProductInOrder.GetCode();
            }
            else
            {
                productInOrder.code = ClassAllStatic.myOrder.productInOrder.Max(x => x.code) + 1;
            }
            if (i > 0)
            {
               
                productInOrder.order = ClassAllStatic.myOrder;
                productInOrder.product = sectorproduct.product;
                
                ClassAllStatic.myOrder.productInOrder.Add(productInOrder);
                ClassAllStatic.myOrder.finalPrice  = productInOrder.product.price * productInOrder.amount + ClassAllStatic.myOrder.finalPrice;
                var messageBox = new CustomMessageBox("המוצר נוסף בהצלחה");
                messageBox.ShowDialog();
            }
        }
    }
}

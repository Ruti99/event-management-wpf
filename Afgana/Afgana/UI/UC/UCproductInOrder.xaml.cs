using Afgana.bl;
using Afgana.model;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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
using System.Xml.Linq;

namespace Afgana.UI.UC
{
    /// <summary>
    /// Interaction logic for UCproductInOrder.xaml
    /// </summary>
    public partial class UCproductInOrder : UserControl
    {
        productInOrder productInOrder;
        public static event Action UpdateTotalPrice; // Event to notify the hosting page about price updates

        public UCproductInOrder(productInOrder productInOrder)
        {
            InitializeComponent();


            
        zevel.Source = MyPicture.GetImage("זבל 4.png ");
            this.DataContext = productInOrder;
            this.productInOrder = productInOrder;
            img.Source = MyPicture.GetImage(productInOrder.product.picture);
            name.Text = productInOrder.product.description;
            price.Text = productInOrder.product.price + "₪";
            amount.Text ="("+productInOrder.amount.ToString()+")";
           
    }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("האם אתה בטוח שברצונך למחוק?", "אישור מחיקה", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                ClassAllStatic.myOrder.productInOrder.Remove(productInOrder);
                ClassAllStatic.myOrder.finalPrice -= productInOrder.product.price * productInOrder.amount;

                if (ClassAllStatic.myOrder.productInOrder.Count == 0)
                {
                    ClassAllStatic.myOrder = null;
                    var messageBox = new CustomMessageBox("אין מוצרים בעגלה");
                    messageBox.ShowDialog();
                }
                else
                {
                    ClassAllStatic.myOrder.finalPrice = Math.Round(ClassAllStatic.myOrder.finalPrice, 2);
                }

                // Update the total price on the hosting page  
                UpdateTotalPrice?.Invoke();

                this.Visibility = Visibility.Collapsed;
            }
        }
    }

}

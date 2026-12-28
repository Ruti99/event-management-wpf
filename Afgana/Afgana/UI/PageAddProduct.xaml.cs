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
    /// Interaction logic for PageAddProduct.xaml
    /// </summary>
    public partial class PageAddProduct : Page
    { product product;
       
        bool p=false;
        public PageAddProduct( )
        {

            InitializeComponent();
            product = new product();
            

            this.DataContext = product;
            img.Height = 150;
            img.Width = 150;
           
            product.code = ServiceProduct.GetCode();
            product.status = true;

        }
        public PageAddProduct(product product):this()
        {
            p= true;
            this.product = product;
            this.DataContext = null;
            this.DataContext = product;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {


            if (Validation.GetHasError(tbN) ||
                    Validation.GetHasError(tbA))


            {
                var messageBox = new CustomMessageBox("קיים ערך לא תקין \n לא ניתן לשמור על המוצר");
                messageBox.ShowDialog();
            }
            else
            {
                if (!p)
                {
                    if (product.description != null && tbN.Text != null && product.price > 0)
                    {
                        ServiceProduct.Add(product);
                        NavigationService.Navigate(new PageAddButton(product));

                    }
                    else
                    {
                        var messageBox = new CustomMessageBox("קיים ערך לא תקין \n לא ניתן לשמור על המוצר");
                        messageBox.ShowDialog();
                    }
                }
                else
                {
                    if (product.description != null && product.price > 0)
                    {
                        ServiceSectorProduct.Update();
                        ServiceProduct.Update();
                        NavigationService.Navigate(new PageAddButton(product));
                    }
                    else
                    {
                        var messageBox = new CustomMessageBox("קיים ערך לא תקין \n לא ניתן לשמור על המוצר");
                        messageBox.ShowDialog();
                    }
                }

            


            }







           

        }

        private void btnPic_Click(object sender, RoutedEventArgs e)
        {
            product.picture = MyPicture.UploadImage_Dlg();
            if (product.picture != null)
            {
                btnPic.Content = "להחלפת תמונה";
                img.Height = 150;
                img.Width = 150;
                img.Source = MyPicture.GetImage(product.picture);
            }

        }
    }
}

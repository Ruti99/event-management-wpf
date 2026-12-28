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

namespace Afgana.UI
{
    /// <summary>
    /// Interaction logic for PageAddButton.xaml
    /// </summary>
    public partial class PageAddButton : Page
    {
        Button btnAdd;
        sectorProduct sectorProduct;
        string[] arr;
        int a = 0;
        product p;
        string sector;
        
        public PageAddButton( product product)
        {
            InitializeComponent();
            p = product;
            creatBUtton();
            sectorProduct=new sectorProduct();
            sectorProduct.code = ServiceSectorProduct.GetCode();
            sectorProduct.product = product;
          

        }
        private void creatBUtton()
        {
            int i = 0;
            CheckBox c;
            foreach (sector s in ServiceSector.GetSector() )
            {
                i++;
                c = new CheckBox();
                string a = s.description;
                c.Content = a;
                wrp.Children.Add( c );
                //האם קיים מוצר למגזר זה 
                if (s.sectorProduct.ToList().FirstOrDefault(x => x.productCode == this.p.code) != null)
                    c.IsChecked = ServiceSectorProduct.GetSectorProduct().Where(x=>x.status).Any(x=> x.product == p);
                c.Checked += C_Checked;
                c.Unchecked += C_Unchecked;
                
               

            }
            arr = new string[i];
            int d = 0;
            foreach (var item in wrp.Children)
            {
                CheckBox c2 = item as CheckBox;
                arr[d] = c2.Content as string;
                d++;
            }


        }

        private void C_Unchecked(object sender, RoutedEventArgs e)
        {
            btAdd.Visibility = Visibility.Visible;
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            foreach(var item in p.sectorProduct.ToList())
            {
                item.status = false;
                ServiceSectorProduct.Update();
            }
            foreach (var item in wrp.Children)
            {                
                CheckBox checkBox = item as CheckBox;
                if(checkBox.IsChecked == true)
                {
                    string sector = checkBox.Content.ToString();
                    sectorProduct sectorProduct = new sectorProduct();
                    sectorProduct.code = ServiceSectorProduct.GetCode();
                    sectorProduct.product = p;
                    sectorProduct.status = true;

                    sectorProduct.sector1 = ServiceSector.GetSector().FirstOrDefault(x => x.description == sector);
                    p.sectorProduct.Add(sectorProduct);
                    ServiceProduct.Update();

                }
                

            }
            var messageBox = new CustomMessageBox("המוצר נוסף בהצלחה למגזר");
            messageBox.ShowDialog();
        }

        private void C_Checked(object sender, RoutedEventArgs e)
        {
            CheckBox c2 = sender as CheckBox;
            arr[a] = c2.Content as string;
            btAdd.Visibility = Visibility.Visible;
            a++;
        }

        
    }
}

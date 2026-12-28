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
    /// Interaction logic for PageAddCity.xaml
    /// </summary>
    public partial class PageAddCity : Page
    {
        city c;
        public PageAddCity()
        {
            InitializeComponent();
            c=new city();
            this.DataContext = c;
            c.code = ServiceCity.GetCode();
            lst.ItemsSource = ServiceCity.GetCity();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (Validation.GetHasError(tbId))
            {
                var messageBox = new CustomMessageBox("הערך שהוזן אינו תקין");
                messageBox.ShowDialog();
            }

            


            city a = ServiceCity.GetCity().FirstOrDefault(x => x.city1 == tbId.Text);
            if (a == null&& c.city1!=null)
            {
                if (ServiceCity.Add(c))
                {
                    var messageBox = new CustomMessageBox("העיר נוספה בהצלחה לרשימת הערים");
                    messageBox.ShowDialog();
                }
                   

            }
            else
            {
                var messageBox = new CustomMessageBox("העיר כבר קיימת ברשימת הערים");
                messageBox.ShowDialog();
                tbId.Text = null;
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            
        }
    }
}

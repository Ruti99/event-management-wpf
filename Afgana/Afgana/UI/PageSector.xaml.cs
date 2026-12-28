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
    /// Interaction logic for PageSector.xaml
    /// </summary>
    public partial class PageSector : Page
    {

        sector sector;
        public PageSector()
        {
            InitializeComponent();
            sector = new sector();
            this.DataContext = sector;
            sector.code = ServiceSector.GetCode();
            lst.ItemsSource = ServiceSector.GetSector();

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (Validation.GetHasError(tbId))
            {
                var messageBox = new CustomMessageBox("הערך שהוזן אינו תקין");
                messageBox.ShowDialog();
            }




            sector a = ServiceSector.GetSector().FirstOrDefault(x => x.description == tbId.Text);
            if (a == null && tbId.Text != null)
            {
                sector.description = tbId.Text;
                if (ServiceSector.Add(sector))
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
    }
}

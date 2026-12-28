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
    /// Interaction logic for PageIshurLakochot.xaml
    /// </summary>
    public partial class PageIshurLakochot : Page
    {
        
        public PageIshurLakochot()
        {
            InitializeComponent();
            lst.ItemsSource = ServiceCastumer.GetCastumer().Where(x => x.isCastumer == true && x.waitForApproval == false).ToList();
           
        }
        //אישור הלקוח והכנסתו לרשימת הלקוחות

        private void bbs_Click(object sender, RoutedEventArgs e)
        {
            if (lst.SelectedItem != null)
            {

                castumer castumer = lst.SelectedItem as castumer;
                castumer.waitForApproval = true;
                ServiceCastumer.Update();
                var messageBox = new CustomMessageBox("הלקוח אושר בהצלחה ונכנס לרשימת הלקוחות");
                messageBox.ShowDialog();
            }
            
        }

        private void GridViewColumn_Click(object sender, RoutedEventArgs e)
        {
            ClassAllStatic.myCastumer.waitForApproval = true;
            
        }
    }
}

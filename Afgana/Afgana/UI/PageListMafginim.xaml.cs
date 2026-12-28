using Afgana.bl;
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
    /// Interaction logic for PageListMafginim.xaml
    /// </summary>
    public partial class PageListMafginim : Page
    {
        public PageListMafginim()
        {
            InitializeComponent();
            lst.ItemsSource = ServiceCastumer.GetCastumer().Where(x => x.isCastumer == false).ToList();
           
        }

        private void bishur_Click(object sender, RoutedEventArgs e)
        {
            ClassAllStatic.myCastumer.waitForApproval=true;
            MessageBox.Show("הלקוח אושר ונכנס לרשימת הלקוחות");
        }
    }
}

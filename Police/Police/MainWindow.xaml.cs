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
using Police.ServiceReference2;

namespace Police
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        ServiceReference2.Service1Client sc;
        ServiceReference2.demoToPrem dtp;
        public MainWindow()
        {
            InitializeComponent();
            sc = new ServiceReference2.Service1Client();
            dtp = new ServiceReference2.demoToPrem();
            lst.ItemsSource = sc.GetDemoToPrem().Where(x=>x.status == null).ToList();
        }

        private void Yes(object sender, RoutedEventArgs e)
        {
            if(lst.SelectedItem != null)
            {
                demoToPrem d = lst.SelectedItem as demoToPrem;
                d.status = true;
                sc.update(d);
                MessageBox.Show("אושר בהצלחה");
                lst.ItemsSource = null;
                lst.ItemsSource = sc.GetDemoToPrem().Where(x => x.status == null).ToList();


            }
        }

        private void No(object sender, RoutedEventArgs e)
        {
            if (lst.SelectedItem != null)
            {
                demoToPrem d = lst.SelectedItem as demoToPrem;
                d.status = false;
                sc.update(d);
                MessageBox.Show("סורב בהצלחה");
                lst.ItemsSource = null;
                lst.ItemsSource = sc.GetDemoToPrem().Where(x => x.status == null).ToList();


            }

        }
    }
}

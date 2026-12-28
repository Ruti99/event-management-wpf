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
using Afgana.ServiceReference1;

namespace Afgana.UI
{
    /// <summary>
    /// Interaction logic for PagePolice.xaml
    /// </summary>
    public partial class PagePolice : Page
    {
        Service1Client sc;
        public PagePolice()
        {
            InitializeComponent();
            sc= new Service1Client();
            List<demoToPrem> dtp = sc.GetDemoToPrem().Where(x=> x.status == null).ToList();
            List<demoToPrem> dtp1 = sc.GetDemoToPrem().Where(x=> x.status == true).ToList();
            List<demoToPrem> dtp2 = sc.GetDemoToPrem().Where(x=> x.status == false).ToList();
            foreach (var item in ServiceDemonstration.GetDemonstration())
            {
                if(dtp.FirstOrDefault(x=> x.codeDemo == item.code) != null)
                    lstCheck.Items.Add(item);
                else
                {
                    if(dtp1.FirstOrDefault(x => x.codeDemo == item.code) != null)
                    {
                        item.status = true;
                        ServiceDemonstration.Update();
                        lstYes.Items.Add(item);
                    }

                        
                    else
                    {
                        if ((dtp2.FirstOrDefault(x => x.codeDemo == item.code ) != null))
                        {
                            item.status = false;
                            ServiceDemonstration.Update();
                            lstNo.Items.Add(item);
                        }


                    }
                }
            }
            
        }

        private void YesBt(object sender, RoutedEventArgs e)
        {
            lstYes.Visibility = Visibility.Visible;
            lstNo.Visibility = Visibility.Collapsed;
            lstCheck.Visibility = Visibility.Collapsed;
        }

        private void NoBt(object sender, RoutedEventArgs e)
        {
            lstYes.Visibility = Visibility.Collapsed;
            lstNo.Visibility = Visibility.Visible;
            lstCheck.Visibility = Visibility.Collapsed;

        }

        private void CheckBt(object sender, RoutedEventArgs e)
        {
            lstYes.Visibility = Visibility.Collapsed;
            lstNo.Visibility = Visibility.Collapsed;
            lstCheck.Visibility = Visibility.Visible;

        }
    }
}

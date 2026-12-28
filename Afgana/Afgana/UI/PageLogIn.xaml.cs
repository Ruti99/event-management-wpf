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
    /// Interaction logic for PageLogIn.xaml
    /// </summary>
    public partial class PageLogIn : Page
    {
        string zeut;
        public PageLogIn()
        {
            InitializeComponent();
            string myID =tbId.Text;
            string zeut=tbId.Text;


        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            castumer c=ServiceCastumer.FindCastumer(tbId.Text);

            if (c == null &&tbId.Text!="000000000" )
            {
                var messageBox = new CustomMessageBox("תעודת הזהות אינה רשומה במערכת אנא הרשם");
                messageBox.ShowDialog();


            }
            else
            {

                if (tbId.Text == "000000000")
                {
                    NavigationService.Navigate(new PageManegerHome());
                }
                else
                {
                    ClassAllStatic.myCastumer = c;
                    if (c.isCastumer == true && c.waitForApproval == true)
                        NavigationService.Navigate(new PageCastumerHome(c));
                    if (c.isCastumer == false && c.waitForApproval == false)
                        NavigationService.Navigate(new PageMafgunHome(c));
                    if (c.isCastumer == true && c.waitForApproval == false)
                        NavigationService.Navigate(new PageWate(c));
                }
                
            }
        }

        private void brishum_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new PageRishum(true,zeut ));
        }

        private void brishumcastumer_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new PageRishum(false,zeut ));
        }
    }
}

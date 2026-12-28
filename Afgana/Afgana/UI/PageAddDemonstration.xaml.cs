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
using Afgana.ServiceReference1;
using Afgana.bl;

namespace Afgana.UI
{
    /// <summary>
    /// Interaction logic for PageAddDemonstration.xaml
    /// </summary>
    public partial class PageAddDemonstration : Page
    {
        ServiceReference1.Service1Client sc = new Service1Client();
        castumer castumer;
        demonstration demonstration;
        DateTime d;
        DateTime d1;
        public PageAddDemonstration(castumer c,DateTime d)
        {
            InitializeComponent();
            castumer = c;
            this.d = d;
            
            cmbCity.ItemsSource = bl.ServiceCity.GetCity();
            demonstration=new demonstration();
            this.DataContext = demonstration;
            demonstration.code = ServiceDemonstration.GetCode();
            demonstration.status = false;
            demonstration.castumerId = c.Id;
            demonstration.demonstrationDate = d;
            demonstration.beginningTime = d;
            
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (demonstration.demonstrationDate.Date < DateTime.Now)
            {
                var messageBox = new CustomMessageBox(" ניתן להוסיף הפגנות עתידיות בלבד");
                messageBox.ShowDialog();
            }
            else
            {
                ServiceReference1.demoToPrem demoToPrem = new ServiceReference1.demoToPrem();
                demoToPrem.status = null;
                demoToPrem.date = demonstration.demonstrationDate;
                demoToPrem.address = demonstration.address;
                demoToPrem.castumerId = demonstration.castumerId;
                demoToPrem.code = sc.GetCode();
                demoToPrem.describe = demonstration.description + demonstration.beginningTime;
                demoToPrem.sector = castumer.sector1.description;
                demoToPrem.codeDemo = demonstration.code;
                sc.AddDemoToPrem(demoToPrem);


                if (Validation.GetHasError(tbr) ||
                   Validation.GetHasError(tbA) ||
                   Validation.GetHasError(t))
                {
                    var messageBox = new CustomMessageBox("קיים ערך לא תקין לא ניתן לשלוח את ההפגנה לאישור");
                    messageBox.ShowDialog();
                    return;
                }
                else
                {
                    if (demonstration.description != null && demonstration.beginningTime != null && demonstration.address != null && demonstration.city1 != null)
                    {
                        demonstration d = ServiceDemonstration.GetDemonstration().Where(x => x.status == true).FirstOrDefault(x => x.beginningTime.Hour == demonstration.beginningTime.Hour && x.city1 == demonstration.city1 && x.address == demonstration.address);
                        if (d != null)
                        {
                            var messageBox = new CustomMessageBox("קיימת כבר הפגנה עם זמן ומיקום זהה להפגנה זו");
                            messageBox.ShowDialog();
                        }

                        else
                        {
                            ServiceDemonstration.Add(demonstration);
                            var messageBox = new CustomMessageBox("הבקשה נשלחה לאישור המשטרה");
                            messageBox.ShowDialog();
                            NavigationService.Navigate(NavigationService.Navigate(new PageCastumerHome(castumer)));
                        }

                    }
                }

            }



        }
    }
}

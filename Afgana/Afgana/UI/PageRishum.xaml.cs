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
    /// Interaction logic for PageRishum.xaml
    /// </summary>
    public partial class PageRishum : Page
    {
        castumer c;
        castumer t;
        public PageRishum(bool a, string zeut)
        {
            InitializeComponent();
            c = new castumer();
            t = new castumer();
            cmbSector.ItemsSource = bl.ServiceSector.GetSector();
            cmbCity.ItemsSource = bl.ServiceCity.GetCity();
            this.DataContext = c;


            c.status = true;
            c.waitForApproval = false;
            //לבדיקה האם הנרשם הוא לקוח או מפגין

            if (a == true)
            {

                c.isCastumer = true;
            }
            else
            {
                c.isCastumer = false;

            }

        }


        private void bsave_Click(object sender, RoutedEventArgs e)
        {
            t=ServiceCastumer.GetCastumer().FirstOrDefault(x => x.Id == c.Id);
            if(t != null )
            {
                var messageBox = new CustomMessageBox("מספר זהות כבר קיים במערכת, נא להזין מספר זהות אחר");
                messageBox.ShowDialog();
                return;

            }
            if (Validation.GetHasError(tbId) ||
                    Validation.GetHasError(tbFN) ||
                    Validation.GetHasError(tbLN) ||
                    Validation.GetHasError(tbA) ||
                    Validation.GetHasError(tbP) ||
                    c.Id=="000000000"||
                    
                    Validation.GetHasError(tbm))
            {
                var messageBox = new CustomMessageBox("קיים ערך לא תקין \n לא ניתן לשמור על המוצר");
                messageBox.ShowDialog();
            }
                
           
            else
            {
               
                c.code = "123";
               
                
                    if (cmbCity.SelectedItem != null && c.gender != null && date.SelectedDate != null && c.firstName != null && c.lastName != null && c.Id != null &&
                        c.email != null && c.phone != null && c.address != null && c.sector1 != null && c.houseNumber != null)
                    {
                        c.bornYear = date.SelectedDate.Value.Year;
                        ServiceCastumer.Add(c);
                        if (c.isCastumer == false)
                        {
                            ClassAllStatic.myCastumer = c;
                            NavigationService.Navigate(new PageMafgunHome(c));
                        }
                        if (c.isCastumer == true)
                        {
                            ClassAllStatic.myCastumer = c;
                            NavigationService.Navigate(new PageWate(c));
                        }
                    }
                    else
                    {

                        var messageBox = new CustomMessageBox(" אחד הפרטים חסרים");
                        messageBox.ShowDialog();
                    }

                



                //הוספת הלקוח או המפגין לרשימות 




            }
        }
        //בדיקה האם הנרשם הוא זכר או נקבה

        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            c.gender = "זכר";
        }

        private void RadioButton_Checked_1(object sender, RoutedEventArgs e)
        {
            c.gender = "נקבה";

        }
    }
}

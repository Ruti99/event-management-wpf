using Afgana.bl;
using Afgana.model;
using Afgana.UI.UC;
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
    /// Interaction logic for PageManegerSceduall2.xaml
    /// </summary>
    public partial class PageManegerSceduall2 : Page
    {
        List<demonstration> lst;
        List<demonstration> lst2;
        demonstration demonstration1;
        public PageManegerSceduall2(string a)
        {
            InitializeComponent();
           
            sector s = ServiceSector.GetSector().FirstOrDefault(x => x.description == a);
            lst=ServiceDemonstration.GetDemonstration().Where(x=>x.castumer.sector1 == s).ToList();
        }

        private void c_SelectedDatesChanged(object sender, SelectionChangedEventArgs e)
        {
            s.Visibility= Visibility.Visible;
            border.Visibility = Visibility.Collapsed;
            wrp.Children.Clear();
            DateTime d = Convert.ToDateTime(c.SelectedDate);
           
            lst2=lst.Where(x=>x.demonstrationDate == d).ToList();
            if (lst2.Count == 0)
            {
                tbevent.Visibility = Visibility.Visible;
                tbevent.Text = "בתאריך" + d.Day + "/" + d.Month + "עדיין אין הפגנות";
            }
                
            else
            {
                tbevent.Visibility = Visibility.Collapsed;
                border.Visibility = Visibility.Visible;
                UcDemonstration UcDemonstration;
                for (int i = 0; i < lst2.Count; i++)
                {
                    demonstration demonstration1=lst2[i];
                    UcDemonstration=new UcDemonstration(demonstration1);
                    UcDemonstration.Margin = new Thickness(8);
                    wrp.Children.Add(UcDemonstration);
                }
                



            }
           

             
        }
    }
}

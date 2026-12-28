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

namespace Afgana.UI.UC
{
    /// <summary>
    /// Interaction logic for UCdemonsentration.xaml
    /// </summary>
    public partial class UCdemonsentration : UserControl
    {
        demonstration demonstration;
        int joins;
        castumer castumer;

        public UCdemonsentration(demonstration demonstration, castumer castumer)
        {
            InitializeComponent();
            this.demonstration = demonstration;
            this.DataContext = demonstration;
            this.castumer = castumer;
            tb.Text=demonstration.demonstrationDate.Day.ToString("00") + "/" + demonstration.demonstrationDate.Month.ToString("00");
            tb1.Text=demonstration.beginningTime.TimeOfDay.ToString();  
            b.Visibility = Visibility.Visible;
            

        }
        public UCdemonsentration(demonstration demonstration, castumer castumer ,bool b )
        {
            InitializeComponent();
            this.demonstration = demonstration;
            this.DataContext = demonstration;
            this.castumer = castumer;
            tb.Text = demonstration.demonstrationDate.Day.ToString("00") + "/" + demonstration.demonstrationDate.Month.ToString("00");
            tb1.Text = demonstration.beginningTime.TimeOfDay.ToString();
            c.Visibility = Visibility.Visible;
            d.Visibility = Visibility.Visible;


        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if(demonstration.joinersInDemo.Any(x=> x.castumer == castumer) == false)
            {
                joinersInDemo joinersInDemo = new joinersInDemo();
                joinersInDemo.code = ServiceJoinersInDemo.GetCode();
                joinersInDemo.demonstration = demonstration;
                joinersInDemo.castumer = castumer;
                joinersInDemo.status = true;
                ServiceJoinersInDemo.Add(joinersInDemo);
                demonstration.joinersInDemo.Add(joinersInDemo);
                demonstration.joins = demonstration.joinersInDemo.Count();
                ServiceDemonstration.Update();
                r.Text = demonstration.joinersInDemo.Count().ToString();
                var MessageBox = new CustomMessageBox("!מחכים לך בכל הכח");
                MessageBox.ShowDialog();
                
            }
            else
            {
                var MessageBox = new CustomMessageBox("קיים כבר");
                MessageBox.ShowDialog();

            }



        }
    }
}

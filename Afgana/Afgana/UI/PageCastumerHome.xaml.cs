using Afgana.model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Afgana.UI
{
    /// <summary>
    /// Interaction logic for PageCastumerHome.xaml
    /// </summary>
    public partial class PageCastumerHome : Page
    {
        castumer c;
        public PageCastumerHome(castumer castumer)
        {
            InitializeComponent();
            c = castumer;
            img.Source = MyPicture.GetImage("user_17740782.png");
            img1.Source = MyPicture.GetImage("אייקון הפגנה.png");
            img2.Source = MyPicture.GetImage("אייקון תגובה.png");
            img3.Source = MyPicture.GetImage("אייקון גלריה.png");
            img7.Source = MyPicture.GetImage("שוטררררררררר.png");
            logo.Source = MyPicture.GetImage("לוגו רותי.png");
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            frm.Navigate(new PageCastumerDemonsentration(c));
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            frm.Navigate(new PageCastumerRespoun(c));
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
           
            frm.Navigate(new PagecastumerPicture(c));
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            frm.Navigate(new PageEzorIsi(c));
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            frm.Navigate(new PagePolice());
        }

        private void Button_Click_5(object sender, RoutedEventArgs e)
        {

        }

        private void Button_Click_6(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new PageHome());
        }
    }
}

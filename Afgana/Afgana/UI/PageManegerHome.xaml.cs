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
    /// Interaction logic for PageManegerHome.xaml
    /// </summary>
    public partial class PageManegerHome : Page
    {
        public PageManegerHome()
        {
            InitializeComponent();
            img.Source = MyPicture.GetImage("user_17740782.png");

            img1.Source = MyPicture.GetImage("אייקון לקוחות.png");
            img2.Source = MyPicture.GetImage("אייקון הפגנה.png");
            img3.Source = MyPicture.GetImage("אייקון לוח זמנים.png");
            img4.Source = MyPicture.GetImage("עגלה.png");
            img5.Source = MyPicture.GetImage("אייקון הזמנות.png");
            img6.Source = MyPicture.GetImage("אייקון מיקומים.png");
            img7.Source = MyPicture.GetImage("collaborative.png");
            logo.Source = MyPicture.GetImage("לוגו רותי.png");

        }


        void Button_Click(object sender, RoutedEventArgs e)
        {
            bt.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EB236F"));
            frm.Navigate(new PageListCastumer());
            bt1.Foreground=Brushes.White;
            bt2.Foreground = Brushes.White;
            bt3.Foreground = Brushes.White;
            bt4.Foreground = Brushes.White;
            bt5.Foreground = Brushes.White;

        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            bt1.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EB9623"));
            frm.Navigate(new PageListMafginim());
            bt.Foreground = Brushes.White;
            bt2.Foreground = Brushes.White;
            bt3.Foreground = Brushes.White;
            bt4.Foreground = Brushes.White;
            bt5.Foreground = Brushes.White;
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {

            bt2.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#23EB88"));
            frm.Navigate(new PageManegerSceduall());
            bt1.Foreground = Brushes.White;
            bt.Foreground = Brushes.White;
            bt3.Foreground = Brushes.White;
            bt4.Foreground = Brushes.White;
            bt5.Foreground = Brushes.White;
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            bt3.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#23A8EB"));
            frm.Navigate(new PageAtarRechishot ());
            bt1.Foreground = Brushes.White;
            bt2.Foreground = Brushes.White;
            bt.Foreground = Brushes.White;
            bt4.Foreground = Brushes.White;
            bt5.Foreground = Brushes.White;
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            bt5.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFF00"));
            frm.Navigate (new PageAddCity ());
            bt1.Foreground = Brushes.White;
            bt2.Foreground = Brushes.White;
            bt3.Foreground = Brushes.White;
            bt.Foreground = Brushes.White;
            bt4.Foreground = Brushes.White;

        }

        

        private void Button_Click_6(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new PageLogIn());
        }

        private void Button_Click_7(object sender, RoutedEventArgs e)
        {
            bt4.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EB4423"));
            frm.Navigate(new PageOrderList());
            bt1.Foreground = Brushes.White;
            bt2.Foreground = Brushes.White;
            bt3.Foreground = Brushes.White;
            bt.Foreground = Brushes.White;
            bt5.Foreground = Brushes.White;
        }
        private void Button_Click_5(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new PageHome());
        }

        private void bt6_Click(object sender, RoutedEventArgs e)
        {
            frm.NavigationService.Navigate(new PageSector());   
        }
    }
}

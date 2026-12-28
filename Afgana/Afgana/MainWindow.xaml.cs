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
using Afgana.UI;

namespace Afgana
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            
            main.Navigate(new UI.PageHome());
            img.Source = MyPicture.GetImage("חץץץץץץץץץץץץ.png");
            img1.Source = MyPicture.GetImage("חץץץץץץץץץץץץץץץץ2.png");
        }

       

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (main.CanGoBack)
            {
                main.GoBack();
            }
            
        }

        private void ForwardButton_Click(object sender, RoutedEventArgs e)
        {
            if (main.CanGoForward)
                
            {
                
                main.GoForward();
            }
           
        }
    }
}

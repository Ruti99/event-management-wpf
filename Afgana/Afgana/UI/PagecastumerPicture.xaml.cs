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

namespace Afgana.UI
{
    /// <summary>
    /// Interaction logic for PagecastumerPicture.xaml
    /// </summary>
    public partial class PagecastumerPicture : Page
    {
        
        castumer c;
        picture picture;
        public PagecastumerPicture(castumer castumer)
        {
            InitializeComponent();
            c = castumer;
            if(c.isCastumer)
            {
                bt.Visibility = Visibility.Visible;
            }
            foreach (picture p in ServiceuPicture.GetPictre())
            {
                Image image = new Image();
                image.Source = MyPicture.GetImage(p.picture1);
                image.Style = (Style)FindResource("RoundedImage");
                image.ToolTip = "מגזר " + p.demonstration1.castumer.sector1.description;
                image.Margin= new Thickness(30);
               

                wrp.Children.Add(image);



            }


        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
           NavigationService.Navigate(new PageAddPicture(c));
        }

       
    }
}

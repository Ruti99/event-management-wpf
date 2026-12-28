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
    /// Interaction logic for PageAddPicture.xaml
    /// </summary>
    public partial class PageAddPicture : Page
    {
        castumer castumer;
        picture picture;
        public PageAddPicture(castumer castumer)
        {
            InitializeComponent();
            picture = new picture();
            this.DataContext = picture;
            this.castumer = castumer; 
            picture.code=bl.ServiceuPicture.GetCode();
            cmb.ItemsSource = ServiceDemonstration.GetActiveDemonstration().Where(x=> x.castumer.sector1 == castumer.sector1).ToList();
            
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            picture.picture1 = MyPicture.UploadImage_Dlg();
            if (picture.picture1 != null)
            {
                
                img.Height = 150;
                img.Width = 150;
                img.Source = MyPicture.GetImage(picture.picture1);
            }

        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if(picture.demonstration1 != null && picture.picture1 != null)
            {
                ServiceuPicture.Add(picture);
                var messageBox = new CustomMessageBox("התמונה נוספה בהצלחה לגלרית התמונות");
                messageBox.ShowDialog();
                
            }
            else
            {
                var messageBox = new CustomMessageBox("אחד הפריטים חסרים ");
                messageBox.ShowDialog();
            }

        }
    }
}

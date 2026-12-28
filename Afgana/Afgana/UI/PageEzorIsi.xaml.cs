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
    /// Interaction logic for PageEzorIsi.xaml
    /// </summary>
    public partial class PageEzorIsi : Page
    {
        castumer castumer;
        public PageEzorIsi(castumer castumer)
        {
            InitializeComponent();
            this.castumer = castumer;
            this.DataContext = castumer;
            cmbCity.ItemsSource = bl.ServiceCity.GetCity();
            img.Source = MyPicture.GetImage("אזור אישי.png");
            createStpOrder();
            createStpAfgana();
            if(castumer.isCastumer == false)
            {
                t.Visibility = Visibility.Visible;
            }
            

        }

        private void createStpAfgana()
        {
            ucAfgana ucAfgana;
            foreach (var joinersInDemo in ServiceJoinersInDemo.GetJoinersInDemo().Where(x => x.castumer == castumer))
            {
                ucAfgana = new ucAfgana(joinersInDemo);
                ucAfgana.Margin = new Thickness(4);
                stp1.Children.Add(ucAfgana);

            }
        }
        private void createStpOrder()
        {
            ucOrder ucOrder;
            foreach (var order in ServiceOrder.GetOrder().Where(x => x.castumer == castumer))
            {
                ucOrder = new ucOrder(order);
                ucOrder.Margin = new Thickness(4);
                stp.Children.Add(ucOrder);

            }
        }

        private void Save(object sender, RoutedEventArgs e)
        {
            if (
                    Validation.GetHasError(tbFN) ||
                    Validation.GetHasError(tbLN) ||
                    Validation.GetHasError(tbA) ||
                    Validation.GetHasError(tbP) ||
                    Validation.GetHasError(tbm))
            {
                var messageBox = new CustomMessageBox("  קיים ערך לא תקין");
                messageBox.ShowDialog();
            }
            else
            {
                if (cmbCity.SelectedItem != null && castumer.firstName != null && castumer.lastName != null && castumer.email != null && castumer.phone != null && castumer.address != null  && castumer.houseNumber != null)
                {
                    ServiceCastumer.Update();
                    var MessageBox = new CustomMessageBox("הפרטים עודכנו בהצלחה");
                    MessageBox.ShowDialog();
                }
                else
                {
                    var MessageBox = new CustomMessageBox("אחד הפריטים חסר");
                    MessageBox.ShowDialog();
                }
            }
                
           
            
        }

        private void Profil(object sender, RoutedEventArgs e)
        {
                              
            profil.Visibility = Visibility.Visible;
            orderB.Style = (Style)FindResource("forChange");
            order.Visibility = Visibility.Collapsed;

        }
        private void Order(object sender, RoutedEventArgs e)
        {
            profil.Visibility=Visibility.Collapsed;
            order.Visibility= Visibility.Visible;
            stp1.Visibility= Visibility.Collapsed;
            stp.Visibility= Visibility.Visible;
        }

        private void Afgana(object sender, RoutedEventArgs e)
        {
            profil.Visibility = Visibility.Collapsed;
            order.Visibility = Visibility.Visible;
            stp.Visibility = Visibility.Collapsed;
            stp1.Visibility = Visibility.Visible;

        }
    }
}

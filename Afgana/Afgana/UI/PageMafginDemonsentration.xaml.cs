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
    /// Interaction logic for PageMafginDemonsentration.xaml
    /// </summary>
    public partial class PageMafginDemonsentration : Page
    {
        castumer castumer;
        DateTime dateTime;
        DateTime now=DateTime.Now;
        
        public PageMafginDemonsentration(castumer castumer)
        {
            InitializeComponent();
            this.castumer = castumer;
            cmbCity.ItemsSource = bl.ServiceCity.GetCity();
            cmbCity.SelectionChanged += CmbCity_SelectionChanged;
            CreateDemonsentration();
        }

        private void CmbCity_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            wrp.Children.Clear();
            dateTime = Convert.ToDateTime(d.SelectedDate);

            foreach (demonstration demonstration in ServiceDemonstration.GetActiveDemonstration().Where(r => r.demonstrationDate >= now).Where(x => x.castumer.sector1 == castumer.sector1).Where(y => y.city1 == cmbCity.SelectedItem).ToList())
            {
                UCdemonsentration uCdemonsentration = new UCdemonsentration(demonstration,castumer);
                uCdemonsentration.Margin = new Thickness(30);
                wrp.Children.Add(uCdemonsentration);
            }
        }

        private void CreateDemonsentration()
        {
            UCdemonsentration uCdemonsentration;
            foreach (demonstration demonstration in ServiceDemonstration.GetActiveDemonstration().Where(r => r.demonstrationDate >= now).Where(x => x.castumer.sector1 == castumer.sector1).ToList())
            {
                uCdemonsentration = new UCdemonsentration(demonstration, castumer);
                uCdemonsentration.Margin = new Thickness(30);
                wrp.Children.Add(uCdemonsentration);
            }
        }

        private void clear(object sender, MouseButtonEventArgs e)
        {
        }

        private void categoryBtn(object sender, RoutedEventArgs e)
        {
        }

        private void crowdBtn(object sender, RoutedEventArgs e)
        {
        }

        private void DatePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            wrp.Children.Clear();
            dateTime = Convert.ToDateTime(d.SelectedDate);

            foreach (demonstration demonstration in ServiceDemonstration.GetActiveDemonstration().Where(r => r.demonstrationDate >= now).Where(x => x.castumer.sector1 == castumer.sector1).Where(y => y.demonstrationDate.Date == dateTime.Date).ToList())
            {
                UCdemonsentration uCdemonsentration = new UCdemonsentration(demonstration, castumer);
                uCdemonsentration.Margin = new Thickness(30);
                wrp.Children.Add(uCdemonsentration);
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            wrp.Children.Clear();
            UCdemonsentration uCdemonsentration;
            foreach (demonstration demonstration in ServiceDemonstration.GetActiveDemonstration().Where(r => r.demonstrationDate >= now).Where(x => x.castumer.sector1 == castumer.sector1).ToList())
            {
                uCdemonsentration = new UCdemonsentration(demonstration, castumer);
                uCdemonsentration.Margin = new Thickness(30);
                wrp.Children.Add(uCdemonsentration);
            }
        }
    }
}

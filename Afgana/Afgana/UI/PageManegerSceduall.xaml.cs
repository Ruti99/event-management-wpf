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
    /// Interaction logic for PageManegerSceduall.xaml
    /// </summary>
    public partial class PageManegerSceduall : Page
    {
        castumer castumer;
        DateTime dateTime;
        bool b = true;
        DateTime now= DateTime.Now;
        public PageManegerSceduall()
        {
            InitializeComponent();
            cmbCity.ItemsSource = bl.ServiceCity.GetCity();
            cmbCity.SelectionChanged += CmbCity_SelectionChanged;
            cmbSector.ItemsSource = bl.ServiceSector.GetSector();
            cmbSector.SelectionChanged += CmbSector_SelectionChanged;
            CreateDemonsentration();
        }

        private void CmbSector_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            wrp.Children.Clear();
            dateTime = Convert.ToDateTime(d.SelectedDate);

            foreach (demonstration demonstration in ServiceDemonstration.GetDemonstration().Where(x => x.demonstrationDate >= now).Where(y => y.castumer.sector1 == cmbSector.SelectedItem).ToList())
            {
                UCdemonsentration uCdemonsentration = new UCdemonsentration(demonstration, castumer, b);
                uCdemonsentration.Margin = new Thickness(30);
                wrp.Children.Add(uCdemonsentration);
            }
        }

        private void CmbCity_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            wrp.Children.Clear();
            dateTime = Convert.ToDateTime(d.SelectedDate);

            foreach (demonstration demonstration in ServiceDemonstration.GetDemonstration().Where(x => x.demonstrationDate >= now).Where(y => y.city1 == cmbCity.SelectedItem).ToList())
            {
                UCdemonsentration uCdemonsentration = new UCdemonsentration(demonstration, castumer,b);
                uCdemonsentration.Margin = new Thickness(30);
                wrp.Children.Add(uCdemonsentration);
            }
        }

        private void CreateDemonsentration()
        {
            UCdemonsentration uCdemonsentration;
            foreach (demonstration demonstration in ServiceDemonstration .GetDemonstration().Where(x => x.demonstrationDate >= now))
            {
                uCdemonsentration = new UCdemonsentration(demonstration, castumer,b);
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

            foreach (demonstration demonstration in ServiceDemonstration.GetDemonstration().Where(x => x.demonstrationDate >= now).Where(y => y.demonstrationDate.Date == dateTime.Date).ToList())
            {
                UCdemonsentration uCdemonsentration = new UCdemonsentration(demonstration, castumer,b);
                uCdemonsentration.Margin = new Thickness(30);
                wrp.Children.Add(uCdemonsentration);
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            wrp.Children.Clear();
            UCdemonsentration uCdemonsentration;
            foreach (demonstration demonstration in ServiceDemonstration.GetDemonstration().Where(x => x.demonstrationDate >= now).ToList())
            {
                uCdemonsentration = new UCdemonsentration(demonstration, castumer,b);
                uCdemonsentration.Margin = new Thickness(30);
                wrp.Children.Add(uCdemonsentration);
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            wrp.Children.Clear();
            UCdemonsentration uCdemonsentration;
            foreach (demonstration demonstration in ServiceDemonstration.GetDemonstration())
            {
                uCdemonsentration = new UCdemonsentration(demonstration, castumer, b);
                uCdemonsentration.Margin = new Thickness(30);
                wrp.Children.Add(uCdemonsentration);
            }
        }
    }
}

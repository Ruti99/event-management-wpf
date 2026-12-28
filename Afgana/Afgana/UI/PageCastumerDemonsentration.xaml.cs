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
using Afgana.bl;
using Afgana.UI.UC;

namespace Afgana.UI
{
    /// <summary>
    /// Interaction logic for PageCastumerDemonsentration.xaml
    /// </summary>
    public partial class PageCastumerDemonsentration : Page
    {
        List<demonstration> lst;
        List<demonstration> lst2;
        castumer castumer;
        DateTime d;

        /// <summary>
        /// דף זה מציג את ההפגנות של לקוח מסוים.
        /// </summary>
        /// <param name="castumer">הלקוח שההפגנות שלו מוצגות.</param>
        public PageCastumerDemonsentration(castumer castumer)
        {
            InitializeComponent();
            this.castumer = castumer;
            sector s = ServiceSector.GetSector().FirstOrDefault(x => x.code == castumer.sector);
            lst = ServiceDemonstration.GetDemonstration().Where(x => x.castumer.sector1 == s).ToList();
            HighlightDatesInCalendar();
        }

        /// <summary>
        /// אירוע זה מתרחש כאשר תאריך נבחר בלוח השנה.
        /// </summary>
        /// <param name="sender">האובייקט ששלח את האירוע.</param>
        /// <param name="e">הנתונים של האירוע.</param>
        private void c_SelectedDatesChanged(object sender, SelectionChangedEventArgs e)
        {
            border.Visibility = Visibility.Collapsed;
            wrp.Children.Clear();
            d = Convert.ToDateTime(c.SelectedDate);

            lst2 = lst.Where(x => x.demonstrationDate == d).ToList();
            bt.Visibility = Visibility.Visible;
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
                    demonstration demonstration1 = lst2[i];
                    UcDemonstration = new UcDemonstration(demonstration1);
                    UcDemonstration.Margin = new Thickness(8);
                    wrp.Children.Add(UcDemonstration);
                }
            }
        }

        /// <summary>
        /// מדגיש את התאריכים בלוח השנה שבהם יש הפגנות.
        /// </summary>
        private void HighlightDatesInCalendar()
        {
            foreach (var demo in lst)
            {
                // Highlight the dates with demonstrations instead of blacking them out
                CalendarDateRange dateRange = new CalendarDateRange(demo.demonstrationDate, demo.demonstrationDate);

            }
        }

        /// <summary>
        /// אירוע זה מתרחש כאשר לוחצים על הכפתור להוספת הפגנה חדשה.
        /// </summary>
        /// <param name="sender">האובייקט ששלח את האירוע.</param>
        /// <param name="e">הנתונים של האירוע.</param>
        private void bt_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new PageAddDemonstration(castumer, d));
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new PageDemonsentrationList(castumer));
        }
    }
}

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
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Afgana.UI
{
    /// <summary>
    /// Interaction logic for PageMafgunHome.xaml
    /// </summary>
    public partial class PageMafgunHome : Page
    {
        castumer castumer;
        
        public PageMafgunHome(castumer castumer)
        {
            InitializeComponent();
            this.castumer = castumer;
            WelcomePanel.Visibility = Visibility.Visible;

            m.Source = MyPicture.GetImage("עגלה.png");
            img.Source = MyPicture.GetImage("user_17740782.png");
            img2.Source = MyPicture.GetImage("אייקון הפגנה.png");
            img4.Source = MyPicture.GetImage("אייקון תגובה.png");
            img3.Source = MyPicture.GetImage("אייקון גלריה.png");
            img1.Source = MyPicture.GetImage("עגלה.png ");
            img10.Source = MyPicture.GetImage("hi.png");
            logo.Source = MyPicture.GetImage("לוגו רותי.png");
        }

        private async void Page_Loaded(object sender, RoutedEventArgs e)
        {
            await TypeText(txtWelcome, "ברוך הבא", 70);
            await TypeText(txtLine1, "כאן אתה יכול להשפיע ולהשמיע", 50);
            await TypeText(txtLine2, "!ולהיות חלק משינוי", 50);
            await TypeText(txtLine3, "הצטרף למפגינים שלנו מכל הארץ", 50);
            await TypeText(txtLine4, "...שתף תמונות, עדכן מיקומים וצור קשר", 50);
            await TypeText(txtLine5, "וקדם את מה שחשוב לך באמת", 50);
            await TypeText(txtLine6, "!העתיד שלך", 70);

        }

        private async Task TypeText(TextBlock textBlock, string text, int delay)
        {
            textBlock.Text = "";
            foreach (char c in text)
            {
                textBlock.Text += c;
                await Task.Delay(delay); // זמן בין תווים (ms)
            }
        }
        private void frm_Navigated(object sender, NavigationEventArgs e)
        {
            // מסתיר את הפאנל של הטקסט
            WelcomePanel.Visibility = Visibility.Collapsed;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            frm.Navigate(new PageShop(castumer));
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            frm.Navigate(new PageMafginDemonsentration(castumer));
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            frm.Navigate(new PagecastumerPicture(castumer));
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            frm.Navigate(new PageMafginRespoune(castumer));
        }

        // ...

        //private void Button_Click_5(object sender, RoutedEventArgs e)
        //{
        //    Popup popup = new Popup();
            
        //        popup.Placement = PlacementMode.Right;
        //        popup.PlacementTarget = sender as UIElement;
        //        popup.Width = 300;
        //        popup.Height = 200;
        //        popup.AllowsTransparency = true;
        //        popup.PopupAnimation = PopupAnimation.Fade;

        //        // Create a StackPanel to hold the customer details
        //        StackPanel stackPanel = new StackPanel();
        //        stackPanel.Background = Brushes.White;
        //        stackPanel.Margin = new Thickness(10);

        //        // Add customer details to the StackPanel
        //        stackPanel.Children.Add(new TextBlock { Text = $"תז: {castumer.Id}" });
        //        stackPanel.Children.Add(new TextBlock { Text = $"שם: {castumer.firstName}" });
        //        stackPanel.Children.Add(new TextBlock { Text = $"שם משפחה: {castumer.lastName}" });
        //        stackPanel.Children.Add(new TextBlock { Text = $"אמייל: {castumer.email}" });
        //        stackPanel.Children.Add(new TextBlock { Text = $"פאלפון: {castumer.phone}" });
        //        stackPanel.Children.Add(new TextBlock { Text = $"כתובת: {castumer.address}" });
        //        stackPanel.Children.Add(new TextBlock { Text = $"מגזר: {castumer.sector1.description}" });

        //    // Set the StackPanel as the content of the Popup
        //    popup.Child = stackPanel;

        //        // Open the Popup
        //        popup.IsOpen = true;

        //        // Create a DispatcherTimer to close the Popup after 10 seconds
        //        DispatcherTimer timer = new DispatcherTimer();
        //        timer.Interval = TimeSpan.FromSeconds(10);
        //        timer.Tick += (s, args) =>
        //        {
        //            popup.IsOpen = false;
        //            timer.Stop();
        //        };
        //        timer.Start();
           
        //}

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            frm.Navigate(new PageSal(castumer));
        }

        private void Button_Click_5(object sender, RoutedEventArgs e)
        {
            frm.Navigate(new PageEzorIsi(castumer));
        }

        private void Button_Click_6(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new PageHome());
        }
    }
   
}

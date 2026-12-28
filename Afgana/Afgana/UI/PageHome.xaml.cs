using Afgana.bl;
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
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using static System.Collections.Specialized.BitVector32;

namespace Afgana.UI
{
    /// <summary>
    /// Interaction logic for PageHome.xaml
    /// </summary>
    public partial class PageHome : Page
    {
        private int counter = 1; // מספר התחלתי
        private int maxCounter = ServiceCastumer.GetCastumer().Count; // תקרה – כאן תבחרי כמה משתתפים "עד הסוף"
        private DispatcherTimer timer;

        public PageHome()
        {
            InitializeComponent();
            img.Source = MyPicture.GetImage("פייסבוק.png");
            img1   .Source = MyPicture.GetImage("טיקטוק.png");
            img2.Source = MyPicture.GetImage("אינסטגרם.png");
            img3.Source = MyPicture.GetImage("יוטיוב.png");
            logoImage.Source = MyPicture.GetImage("לוגו רותי עם סלוגן.png");
            StartCounter();
            Storyboard storyboard = (Storyboard)this.Resources["LogoIntroAnimation"];
            storyboard.Begin();
        }

        private void StartCounter()
        {
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(150); // שינוי מהירות פה
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (counter >= maxCounter)
            {
                timer.Stop();
                CounterText.Foreground = new SolidColorBrush(Colors.ForestGreen); // צבע אחרי שהסתיים
                return;
            }

            counter += 1; // שינוי קצב העלייה פה
            CounterText.Text = counter.ToString("N0"); // מציג עם פסיקים, לדוגמה: 123,457
        }

        private void btLogIn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new PageLogIn());
        }
    }
}
       

        
    

    
    

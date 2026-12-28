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
using System.Windows.Shapes;

namespace Afgana.UI
{
    /// <summary>
    /// Interaction logic for CustomMessageBox.xaml
    /// </summary>
    public partial class CustomMessageBox : Window
    {

        public CustomMessageBox(string message)
        {
            InitializeComponent();
            MessageTextBlock.Text = message;
            Loaded += CustomMessageBox_Loaded;
        }

        private void CustomMessageBox_Loaded(object sender, RoutedEventArgs e)
        {
            // חישוב מיקום מרכז המסך אופקית
            double screenWidth = SystemParameters.WorkArea.Width;
            double windowWidth = this.Width;

            this.Left = (screenWidth - windowWidth) / 2; // מיקום אופקי במרכז
            this.Top = -this.Height; // מתחיל מחוץ למסך, למעלה

            // אנימציה להחלקה לחלק העליון
            DoubleAnimation animation = new DoubleAnimation
            {
                From = -this.Height, // מתחיל מעל המסך
                To = this.Height * 0.5, // מגיע לראש העמוד
                Duration = TimeSpan.FromSeconds(0.5),
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseInOut }
            };

            this.BeginAnimation(TopProperty, animation);
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            // Animation to slide back up
            DoubleAnimation animation = new DoubleAnimation
            {
                From = this.Top,
                To = -this.Height, // Slide out of the screen
                Duration = TimeSpan.FromSeconds(0.5),
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseInOut }
            };

            animation.Completed += (s, args) => this.Close(); // Close the window after animation
            this.BeginAnimation(TopProperty, animation);
        }
    }
}

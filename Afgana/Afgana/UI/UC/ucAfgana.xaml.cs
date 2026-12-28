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

namespace Afgana.UI.UC
{
    /// <summary>
    /// Interaction logic for ucAfgana.xaml
    /// </summary>
    public partial class ucAfgana : UserControl
    {
        demonstration demonstration;
        public ucAfgana( joinersInDemo joinersInDemo)
        {
            InitializeComponent();
            this.demonstration = joinersInDemo.demonstration;
            this.DataContext = joinersInDemo.demonstration; 
            date1.Text=demonstration.beginningTime.TimeOfDay.ToString();
            date.Text = demonstration.demonstrationDate.Day.ToString("00") + "/" + demonstration.demonstrationDate.Month.ToString("00");
        }
    }
}

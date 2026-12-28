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
    /// Interaction logic for ucOrder.xaml
    /// </summary>
    public partial class ucOrder : UserControl
    {
        order order;
        public ucOrder(order order)
        {
            InitializeComponent();
            this.order = order;

            this.DataContext = order;
            num.Text = (order.code+1632).ToString();
            date.Text = order.date.Day.ToString("00") + "/" + order.date.Month.ToString("00");
        }
    }
}

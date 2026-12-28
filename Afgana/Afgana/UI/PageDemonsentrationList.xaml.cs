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

namespace Afgana.UI
{
    /// <summary>
    /// Interaction logic for PageDemonsentrationList.xaml
    /// </summary>
    public partial class PageDemonsentrationList : Page
    {
        castumer castumer;
        public PageDemonsentrationList( castumer castumer)
        {
            InitializeComponent();
            lst.ItemsSource= ServiceDemonstration.GetDemonstration().Where(x => x.castumer.Id == castumer.Id).ToList();
        }
    }
}

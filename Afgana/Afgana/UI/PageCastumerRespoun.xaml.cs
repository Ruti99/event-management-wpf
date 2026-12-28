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
    /// Interaction logic for PageCastumerRespoun.xaml
    /// </summary>
    public partial class PageCastumerRespoun : Page
    {
        List<respoun> lst;
        TextBlock t;
        UCRespound uCRespound;
        public PageCastumerRespoun(castumer castumer)
        {
            InitializeComponent();
            
            lst =ServiceRespoun.GetRespoun().Where(x=>x.demonstration.castumerId==castumer.Id).ToList();
            for (int i = 0; i < lst.Count; i++)
            {
                uCRespound = new UCRespound(lst[ i]);
                uCRespound.Margin = new Thickness(30);
                wrp.Children.Add(uCRespound);
            }
            

        }

    }
}

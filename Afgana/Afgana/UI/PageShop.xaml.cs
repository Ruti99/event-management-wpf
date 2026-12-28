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
    /// Interaction logic for PageShop.xaml
    /// </summary>
    public partial class PageShop : Page
    {
        
        castumer castumer;
        public PageShop(castumer castumer)
        {
            InitializeComponent();
            ClassAllStatic.myOrder = new order();
            
            
            ClassAllStatic.myOrder.date = DateTime.Now;
            ClassAllStatic.myOrder.isSand = false;
            ClassAllStatic.myOrder.castumerId = castumer.Id;
            this.castumer = castumer;
            CreateWine();
        }
        private void CreateWine()
        {
            UCproduct uCProduct;
            foreach (sectorProduct product in ServiceSectorProduct.GetSectorProduct().Where(x => x.sector1 == castumer.sector1&& x.status).ToList())

            {
                uCProduct = new UCproduct(product);
                uCProduct.Margin = new Thickness(30);
                wr.Children.Add(uCProduct);

            }

        }
    }
}

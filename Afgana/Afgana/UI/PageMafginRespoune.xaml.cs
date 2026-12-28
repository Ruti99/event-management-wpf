using Afgana.bl;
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

namespace Afgana.UI
{
    /// <summary>
    /// Interaction logic for PageMafginRespoune.xaml
    /// </summary>
    public partial class PageMafginRespoune : Page
    {
        castumer castumer;
        respoun respoun;
        public PageMafginRespoune(castumer castumer)
        {
            InitializeComponent();
            this.castumer = castumer;
            respoun = new respoun();
            respoun.code = ServiceRespoun.GetCode();
            respoun.id = castumer.Id;
            this.DataContext = respoun;
            var list = ServiceJoinersInDemo.GetJoinersInDemo().Where(x => x.castumer == castumer).ToList();
            List<demonstration> list2 = new List<demonstration>();
            foreach ( joinersInDemo item in list ) 
            {
                list2.Add(item.demonstration);
            }
            cmb.ItemsSource = list2;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (Validation.GetHasError(tbN) )
                  
            {
                var messageBox = new CustomMessageBox("קיים ערך לא תקין \n לא ניתן לשמור על המוצר");
                messageBox.ShowDialog();
            }
            else
            {
                respoun.castumer = castumer;
                respoun.demonstration = cmb.SelectedItem as demonstration;
                if (respoun.content != null && respoun.demonstration != null)
                {
                    ServiceRespoun.Add(respoun);
                    var MessageBox = new CustomMessageBox("התגובה נשלחה ");
                    MessageBox.ShowDialog();
                }
                else
                {
                    var messageBox = new CustomMessageBox("אחד הפריטים חסרים ");
                    messageBox.ShowDialog();
                }

            }
           
        }
    }
}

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
using System.Windows.Shapes;

namespace Tovary_avto
{
    /// <summary>
    /// Логика взаимодействия для WindowPages_example.xaml
    /// </summary>
    public partial class WindowPages_example : Window
    {
        public WindowPages_example()
        {
            InitializeComponent();
            ManagerClass.MaimFrame = framPages1;
            framPages1.Navigate(new Page_example_1());
        }

        private void framPages1_ContentRendered(object sender, EventArgs e)
        {

        }

        private void btnGo_Click(object sender, RoutedEventArgs e)
        {
           ManagerClass.MaimFrame.Navigate(new Page_Ex_2());
        }
    }
}

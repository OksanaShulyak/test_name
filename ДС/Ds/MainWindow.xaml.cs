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

namespace Ds
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnGrupp_Click(object sender, RoutedEventArgs e)
        {
            var Grup = new Grupp();
            Grup.ShowDialog();
        }

        private void btnChild_Click(object sender, RoutedEventArgs e)
        {
            var Ch = new Chaild();
            Ch.ShowDialog();
        }

        private void btnParent_Click(object sender, RoutedEventArgs e)
        {
            var Pr = new Parents();
            Pr.ShowDialog();
        }

        private void btnVospit_Click(object sender, RoutedEventArgs e)
        {
            var V = new Vospits();
            V.ShowDialog();
        }
    }
}

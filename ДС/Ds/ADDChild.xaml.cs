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

namespace Ds
{
    /// <summary>
    /// Логика взаимодействия для ADDChild.xaml
    /// </summary>
    public partial class ADDChild : Window
    {
        DSEntities cont = new DSEntities();
        public ADDChild(DSEntities cont, Ребенок ch)
        {
            InitializeComponent();
            this.cont = cont;
            cmbChild.ItemsSource = cont.Группа.ToList();
            this.DataContext = ch;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            cont.SaveChanges();
            this.Close();
        }
    }
}

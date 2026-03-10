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
    /// Логика взаимодействия для ADDParents.xaml
    /// </summary>
    public partial class ADDParents : Window
    {
        DSEntities cont = new DSEntities();
        public ADDParents(DSEntities cont, Родитель per)
        {
            InitializeComponent();
            this.cont = cont;
            cmbPer.ItemsSource = cont.КатегорияРод.ToList();
            cmbChild.ItemsSource = cont.Ребенок.ToList();
            this.DataContext = per;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            cont.SaveChanges();
            this.Close();
        }
    }
}

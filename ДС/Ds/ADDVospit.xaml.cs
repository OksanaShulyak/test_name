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
    /// Логика взаимодействия для ADDVospit.xaml
    /// </summary>
    public partial class ADDVospit : Window
    {
        DSEntities cont = new DSEntities();
        public ADDVospit(DSEntities cont, Воспитатель vos)
        {
            InitializeComponent();
            this.cont = cont;
            cmbVosp.ItemsSource = cont.Категория.ToList();
            this.DataContext = vos;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            cont.SaveChanges();
            this.Close();
        }
    }
}

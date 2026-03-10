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
    /// Логика взаимодействия для ADDGrupp.xaml
    /// </summary>
    public partial class ADDGrupp : Window
    {
        DSEntities cont = new DSEntities();
        public ADDGrupp(DSEntities cont, Группа gr)
        {
            InitializeComponent();
            this.cont = cont;
            cmbVospit.ItemsSource = cont.Воспитатель.ToList();
           // cont = new DSEntities();
            this.DataContext = gr;
           /* foreach (var v in cont.Воспитатель.ToList())
            {
                cmbVospit.Items.Add(v.ФИО.ToString());
            }*/
           
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            cont.SaveChanges();
            this.Close();
        }
    }
}

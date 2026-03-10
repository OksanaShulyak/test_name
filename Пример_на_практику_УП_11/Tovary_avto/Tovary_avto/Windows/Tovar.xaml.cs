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
    /// Логика взаимодействия для Tovar.xaml
    /// </summary>
    public partial class Tovar : Window
    {
        TradeEntities2 cont = new TradeEntities2();
        public Tovar()
        {
            InitializeComponent();
            DtgTov.ItemsSource = cont.Product.ToList();

        }


        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {/*
            var ad_tov = new AddTovarNew();
            ad_tov.Show();
            */
           
            var ad_tov = new Product();
            cont.Product.Add(ad_tov);
            var win = new AddTovarNew(cont, ad_tov);
            win.ShowDialog();
            DtgTov.ItemsSource = cont.Product.ToList();
            
        }

        private void btnPage_Click(object sender, RoutedEventArgs e)
        {
            var pag= new WindowPages_example();
            pag.Show();
        }
    }
}

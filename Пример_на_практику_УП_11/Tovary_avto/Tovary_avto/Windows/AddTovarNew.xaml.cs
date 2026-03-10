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
    /// Логика взаимодействия для AddTovarNew.xaml
    /// </summary>
    public partial class AddTovarNew : Window
    {
        TradeEntities2 cont = new TradeEntities2();
        public AddTovarNew(TradeEntities2 cont, Product pr)
        {
            InitializeComponent();
            this.cont = cont;
            //KatTov - название элемента ComboBox, ProductCategory - таблица, из которой берутся значения для заполнения
            KatTov.ItemsSource = cont.ProductCategory.ToList();
            CmbProizvod.ItemsSource = cont.ProductManufacturer.ToList();
            CmbNameTov.ItemsSource = cont.ProductName.ToList();

           
            this.DataContext = pr;

            
            //заполнение и вывод значений из таблицы поставщики
            foreach (var v in cont.ProductSupplier.ToList())
            {
                PostTov.Items.Add(v.ProductSupplierName.ToString());
            }
            
           
        }

        private void SaveTov_Click(object sender, RoutedEventArgs e)
        {
            cont.SaveChanges();// Сохранение контекста заполненных полей
            this.Close(); //закрытие текущего окна
        }

        private void KatTov_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}

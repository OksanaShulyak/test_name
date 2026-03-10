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
using Excel = Microsoft.Office.Interop.Excel;
using Microsoft.Office.Interop.Excel;

namespace Ds
{
    /// <summary>
    /// Логика взаимодействия для Chaild.xaml
    /// </summary>
    public partial class Chaild : System.Windows.Window
    {
        DSEntities cont = new DSEntities();
        public Chaild()
        {
            InitializeComponent();
            dtgChild.ItemsSource = cont.Ребенок.ToList();

          
            foreach (var g in cont.Группа.ToList())
            {
                cmbGrupChild.Items.Add(g.НаименованиеГрупппы.ToString());
            }
           
        }

        private void tbxPoiskChild_TextChanged(object sender, TextChangedEventArgs e)
        {
            dtgChild.ItemsSource = cont.Ребенок.Where(k => k.ФИО.ToString().Contains(tbxPoiskChild.Text)).ToList();
            if (tbxPoiskChild.Text == "")
            {
                dtgChild.ItemsSource = cont.Ребенок.ToList();
            }
        }

        private void cmbGrupChild_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string cmb = cmbGrupChild.SelectedItem.ToString();
            dtgChild.ItemsSource = cont.Ребенок.Where(k => k.Группа.НаименованиеГрупппы.Contains(cmb)).ToList();
        }

        private void btnPrint_Click(object sender, RoutedEventArgs e)
        {
            System.Windows.Controls.PrintDialog printDialog = new System.Windows.Controls.PrintDialog();
            if ((bool)printDialog.ShowDialog().GetValueOrDefault())
            {
                Size pageSizi = new Size(printDialog.PrintableAreaWidth, printDialog.PrintableAreaHeight);
                dtgChild.Measure(pageSizi);
                dtgChild.Arrange(new Rect(5, 5, pageSizi.Width, pageSizi.Height));
                printDialog.PrintVisual(dtgChild, Title);
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            Excel.Application excel = new Excel.Application();
            excel.Visible = true;
            Workbook workbook = excel.Workbooks.Add(System.Reflection.Missing.Value);
            Worksheet sheet1 = (Worksheet)workbook.Sheets[1];

            for (int j = 0; j < dtgChild.Columns.Count; j++)
            {
                Range myRange = (Range)sheet1.Cells[1, j + 1];
                sheet1.Cells[1, j + 1].Font.Bold = true;
                sheet1.Columns[j + 1].ColumnWidth = 25;
                myRange.Value2 = dtgChild.Columns[j].Header;
            }
            for (int i = 0; i < dtgChild.Columns.Count; i++)

                for (int j = 0; j < dtgChild.Items.Count; j++)
                {

                    TextBlock b = dtgChild.Columns[i].GetCellContent(dtgChild.Items[j]) as TextBlock;
                    Microsoft.Office.Interop.Excel.Range myRange = (Microsoft.Office.Interop.Excel.Range)sheet1.Cells[j + 2, i + 1];
                    myRange.Value2 = b.Text;
                }
        }

        private void btnDel_Click(object sender, RoutedEventArgs e)
        {
            var row = dtgChild.SelectedItem as Ребенок; //получение строки из таблицы
            //ели строку не выбрали для удаления проверка
            if (row == null)
            {
                MessageBox.Show("Необходимо выбрать строку, чтобы удалить");
                return;
            }
            //окно с сообщением об удалении строки и кнопками Да/Нет/Отмена
            MessageBoxResult result = MessageBox.Show("Вы уверены, что хотите удалить сторку?", "Удалить вопрос",
                MessageBoxButton.YesNoCancel
                , MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                cont.Ребенок.Remove(row);
                cont.SaveChanges();
                MessageBox.Show("Строка удалена!");
                dtgChild.ItemsSource = cont.Ребенок.ToList(); // показывает записанную строку
            }

        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            var addCh = new Ребенок();
            cont.Ребенок.Add(addCh);
            var win = new ADDChild(cont, addCh);
            win.ShowDialog();
            dtgChild.ItemsSource = cont.Ребенок.ToList();

           
        }
    }
}

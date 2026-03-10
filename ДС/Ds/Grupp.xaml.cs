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
    /// Логика взаимодействия для Grupp.xaml
    /// </summary>
    public partial class Grupp : System.Windows.Window
    {
        DSEntities cont = new DSEntities();
        public Grupp()
        {
            InitializeComponent();
            dtgGrupp.ItemsSource = cont.Группа.ToList();
        
            foreach (var g in cont.Группа.ToList())
            {
                cmbGrup.Items.Add(g.НаименованиеГрупппы.ToString());
            }
        }

        private void cmbGrup_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string cmb = cmbGrup.SelectedItem.ToString();
            dtgGrupp.ItemsSource = cont.Группа.Where(k => k.НаименованиеГрупппы.Contains(cmb)).ToList();
        }

        private void tbxPoisk_TextChanged(object sender, TextChangedEventArgs e)
        {
            dtgGrupp.ItemsSource = cont.Группа.Where(k => k.Воспитатель.ФИО.ToString().Contains(tbxPoisk.Text)).ToList();
            if (tbxPoisk.Text == "")
            {
                dtgGrupp.ItemsSource = cont.Ребенок.ToList();
            }
        }

        private void btnAddGr_Click(object sender, RoutedEventArgs e)
        {
            var addGr = new Группа(); 
            cont.Группа.Add(addGr); 
            var win = new ADDGrupp(cont, addGr);
            win.ShowDialog();
            dtgGrupp.ItemsSource = cont.Группа.ToList(); 
        }

        private void btnDell_Click(object sender, RoutedEventArgs e)
        {
            var row = dtgGrupp.SelectedItem as Группа; //получение строки из таблицы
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
                cont.Группа.Remove(row);
                cont.SaveChanges();
                MessageBox.Show("Строка удалена!");
                dtgGrupp.ItemsSource = cont.Группа.ToList(); // показывает записанную строку
            }

        }

        private void btnPrint_Click(object sender, RoutedEventArgs e)
        {
            System.Windows.Controls.PrintDialog printDialog = new System.Windows.Controls.PrintDialog();
            if ((bool)printDialog.ShowDialog().GetValueOrDefault())
            {
                Size pageSizi = new Size(printDialog.PrintableAreaWidth, printDialog.PrintableAreaHeight);
                dtgGrupp.Measure(pageSizi);
                dtgGrupp.Arrange(new Rect(5, 5, pageSizi.Width, pageSizi.Height));
                printDialog.PrintVisual(dtgGrupp, Title);
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            Excel.Application excel = new Excel.Application();
            excel.Visible = true;
            Workbook workbook = excel.Workbooks.Add(System.Reflection.Missing.Value);
            Worksheet sheet1 = (Worksheet)workbook.Sheets[1];

            for (int j = 0; j < dtgGrupp.Columns.Count; j++)
            {
                Range myRange = (Range)sheet1.Cells[1, j + 1];
                sheet1.Cells[1, j + 1].Font.Bold = true;
                sheet1.Columns[j + 1].ColumnWidth = 25;
                myRange.Value2 = dtgGrupp.Columns[j].Header;
            }
            for (int i = 0; i < dtgGrupp.Columns.Count; i++)

                for (int j = 0; j < dtgGrupp.Items.Count; j++)
                {

                    TextBlock b = dtgGrupp.Columns[i].GetCellContent(dtgGrupp.Items[j]) as TextBlock;
                    Microsoft.Office.Interop.Excel.Range myRange = (Microsoft.Office.Interop.Excel.Range)sheet1.Cells[j + 2, i + 1];
                    myRange.Value2 = b.Text;
                }
        }
    }
}

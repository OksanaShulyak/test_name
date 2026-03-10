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
    /// Логика взаимодействия для Vospits.xaml
    /// </summary>
    public partial class Vospits : System.Windows.Window
    {
        DSEntities cont = new DSEntities();
        public Vospits()
        {
            InitializeComponent();
            dtgVosp.ItemsSource = cont.Воспитатель.ToList();
            foreach (var k in cont.Категория.ToList())
            {
                cmbKatVosp.Items.Add(k.НаименованиеКатВосп.ToString());
            }
        }

        private void tbxPoisk_TextChanged(object sender, TextChangedEventArgs e)
        {
            dtgVosp.ItemsSource = cont.Воспитатель.Where(k => k.ФИО.ToString().Contains(tbxPoisk.Text)).ToList();
            if (tbxPoisk.Text == "")
            {
                dtgVosp.ItemsSource = cont.Ребенок.ToList();
            }
        }

        private void cmbKatVosp_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string cmb = cmbKatVosp.SelectedItem.ToString();
            dtgVosp.ItemsSource = cont.Воспитатель.Where(k => k.Категория.НаименованиеКатВосп.Contains(cmb)).ToList();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            var addVos = new Воспитатель();
            cont.Воспитатель.Add(addVos);
            var win = new ADDVospit(cont, addVos);
            win.ShowDialog();
            dtgVosp.ItemsSource = cont.Воспитатель.ToList();

           
        }

        private void btnDel_Click(object sender, RoutedEventArgs e)
        {
            var row = dtgVosp.SelectedItem as Воспитатель; //получение строки из таблицы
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
                cont.Воспитатель.Remove(row);
                cont.SaveChanges();
                MessageBox.Show("Строка удалена!");
                dtgVosp.ItemsSource = cont.Воспитатель.ToList(); // показывает записанную строку
            }

        }

        private void btnPrint_Click(object sender, RoutedEventArgs e)
        {
            System.Windows.Controls.PrintDialog printDialog = new System.Windows.Controls.PrintDialog();
            if ((bool)printDialog.ShowDialog().GetValueOrDefault())
            {
                Size pageSizi = new Size(printDialog.PrintableAreaWidth, printDialog.PrintableAreaHeight);
                dtgVosp.Measure(pageSizi);
                dtgVosp.Arrange(new Rect(5, 5, pageSizi.Width, pageSizi.Height));
                printDialog.PrintVisual(dtgVosp, Title);
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            Excel.Application excel = new Excel.Application();
            excel.Visible = true;
            Workbook workbook = excel.Workbooks.Add(System.Reflection.Missing.Value);
            Worksheet sheet1 = (Worksheet)workbook.Sheets[1];

            for (int j = 0; j < dtgVosp.Columns.Count; j++)
            {
                Range myRange = (Range)sheet1.Cells[1, j + 1];
                sheet1.Cells[1, j + 1].Font.Bold = true;
                sheet1.Columns[j + 1].ColumnWidth = 25;
                myRange.Value2 = dtgVosp.Columns[j].Header;
            }
            for (int i = 0; i < dtgVosp.Columns.Count; i++)

                for (int j = 0; j < dtgVosp.Items.Count; j++)
                {

                    TextBlock b = dtgVosp.Columns[i].GetCellContent(dtgVosp.Items[j]) as TextBlock;
                    Microsoft.Office.Interop.Excel.Range myRange = (Microsoft.Office.Interop.Excel.Range)sheet1.Cells[j + 2, i + 1];
                    myRange.Value2 = b.Text;
                }
        }
    }
}

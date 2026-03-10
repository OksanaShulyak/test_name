using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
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

namespace Tovary_avto
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        TradeEntities2 cont = new TradeEntities2();
        public MainWindow()
        {
            InitializeComponent();
        }
        public
        DataTable Select(string selectSQL)
        {
            DataTable dataTable = new DataTable("dataBase");
            //Прописываем строку подключения
            SqlConnection sqlConnection = new SqlConnection(@"data source=201-01\SQLEXPRESS;initial catalog=Trade;integrated security=True;MultipleActiveResultSets=True;App=EntityFramework&quot;");
            sqlConnection.Open();
            SqlCommand sqlCommand = sqlConnection.CreateCommand();
            sqlCommand.CommandText = selectSQL;
            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
            sqlDataAdapter.Fill(dataTable);
            return dataTable;
        }
        private void BtnEnter_Click(object sender, RoutedEventArgs e)
        {
            //var n = new Tovar();
            //this.Close();
            //n.Show();

            if (TbLogin.Text.Length > 0) // проверяем введён ли логин
            {
                if (PsBox.Password.Length > 0) // проверяем введён ли пароль
                {
                    // ищем в базе данных пользователя с такими данными
                    DataTable dt_user = Select("SELECT * FROM [dbo].[User] WHERE [UserLogin] = '" + TbLogin.Text + "' AND [UserPassword ] = '" + PsBox.Password + "'");
                    if (dt_user.Rows.Count > 0) // если такая запись существует
                    {
                        var wTov = new Tovar(); //при успешной авторизации
                        wTov.ShowDialog();//откроется окно
                        this.Close();
                        
                    }
                    else
                        MessageBox.Show("Пользователя не найден"); // выводим ошибку
                }
                else
                    MessageBox.Show("Введите пароль"); // выводим ошибку
            }
            else
                MessageBox.Show("Введите логин"); // выводим ошибку
        }
    }
    }


using System;
using System.Collections.Generic;
using System.Data;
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

namespace КУРСАЧ
{
    /// <summary>
    /// Логика взаимодействия для CuratorsWindow.xaml
    /// </summary>
    public partial class CuratorsWindow : Window
    {
        DatabaseHelper db = new DatabaseHelper();

        public CuratorsWindow()
        {
            InitializeComponent();
            LoadCurators();
        }

        private void LoadCurators()
        {
            DataTable curators = db.GetCurators();
            CuratorsGrid.ItemsSource = curators.DefaultView;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                MessageBox.Show("Введите ФИО!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            db.AddCurator(NameBox.Text);
            LoadCurators();
            NameBox.Clear();
            MessageBox.Show("Куратор добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (CuratorsGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите куратора!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Получаем ID выбранного куратора
            DataRowView row = (DataRowView)CuratorsGrid.SelectedItem;
            int id = Convert.ToInt32(row["Id"]);

            if (MessageBox.Show("Удалить куратора?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                db.DeleteCurator(id);
                LoadCurators();
                MessageBox.Show("Куратор удален!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}

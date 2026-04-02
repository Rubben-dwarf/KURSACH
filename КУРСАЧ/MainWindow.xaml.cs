using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace КУРСАЧ
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        DatabaseHelper db = new DatabaseHelper();
        
        public MainWindow()
        {
            InitializeComponent();
            LoadRating(); // Загружаем рейтинг при запуске
        }
        
        private void OpenCurators_Click(object sender, RoutedEventArgs e)
        {
            CuratorsWindow window = new CuratorsWindow();
            window.ShowDialog(); // Открываем окно кураторов
            LoadRating(); // Обновляем рейтинг после закрытия
        }
        
        private void OpenGroups_Click(object sender, RoutedEventArgs e)
        {
            GroupsWindow window = new GroupsWindow();
            window.ShowDialog();
            LoadRating();
        }
        
        private void OpenStudents_Click(object sender, RoutedEventArgs e)
        {
            StudentsWindow window = new StudentsWindow();
            window.ShowDialog();
            LoadRating();
        }
        
        private void RefreshRating_Click(object sender, RoutedEventArgs e)
        {
            LoadRating();
            MessageBox.Show("Рейтинг обновлен!", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        
        private void LoadRating()
        {
            DataTable rating = db.CalculateRating();
            RatingGrid.ItemsSource = rating.DefaultView;
        }
    }
}


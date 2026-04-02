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
    /// Логика взаимодействия для GroupsWindow.xaml
    /// </summary>
    public partial class GroupsWindow : Window
    {
        DatabaseHelper db = new DatabaseHelper();

        public GroupsWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            // Загружаем группы
            DataTable groups = db.GetGroups();
            GroupsGrid.ItemsSource = groups.DefaultView;

            // Загружаем кураторов в комбобокс
            DataTable curators = db.GetCurators();
            CuratorCombo.ItemsSource = curators.DefaultView;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                MessageBox.Show("Введите название группы!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (CuratorCombo.SelectedItem == null)
            {
                MessageBox.Show("Выберите куратора!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DataRowView selectedCurator = (DataRowView)CuratorCombo.SelectedItem;
            int curatorId = Convert.ToInt32(selectedCurator["Id"]);

            db.AddGroup(NameBox.Text, curatorId);
            LoadData();
            NameBox.Clear();
            CuratorCombo.SelectedItem = null;
            MessageBox.Show("Группа добавлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (GroupsGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите группу!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DataRowView row = (DataRowView)GroupsGrid.SelectedItem;
            int id = Convert.ToInt32(row["Id"]);

            if (MessageBox.Show("Удалить группу? Все студенты группы тоже удалятся!",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                db.DeleteGroup(id);
                LoadData();
                MessageBox.Show("Группа удалена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}

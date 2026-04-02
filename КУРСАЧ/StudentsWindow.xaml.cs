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
    /// Логика взаимодействия для StudentsWindow.xaml
    /// </summary>
    public partial class StudentsWindow : Window
    {
        DatabaseHelper db = new DatabaseHelper();
        DataTable studentsTable;
        int selectedStudentId = -1; // -1 значит ничего не выбрано

        public StudentsWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            // Загружаем студентов
            studentsTable = db.GetStudents();
            StudentsGrid.ItemsSource = studentsTable.DefaultView;

            // Загружаем группы в комбобокс
            DataTable groups = db.GetGroups();
            GroupCombo.ItemsSource = groups.DefaultView;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            // Простая проверка
            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                MessageBox.Show("Введите ФИО!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (GroupCombo.SelectedItem == null)
            {
                MessageBox.Show("Выберите группу!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Получаем ID группы
            DataRowView selectedGroup = (DataRowView)GroupCombo.SelectedItem;
            int groupId = Convert.ToInt32(selectedGroup["Id"]);

            // Добавляем студента
            db.AddStudent(
                NameBox.Text,
                groupId,
                Convert.ToInt32(AttendanceBox.Text),
                Convert.ToDouble(GradeBox.Text)
            );

            LoadData(); // Обновляем список
            Clear_Click(sender, e); // Очищаем форму
            MessageBox.Show("Студент добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Update_Click(object sender, RoutedEventArgs e)
        {
            if (selectedStudentId == -1)
            {
                MessageBox.Show("Выберите студента для обновления!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DataRowView selectedGroup = (DataRowView)GroupCombo.SelectedItem;
            int groupId = Convert.ToInt32(selectedGroup["Id"]);

            db.UpdateStudent(
                selectedStudentId,
                NameBox.Text,
                groupId,
                Convert.ToInt32(AttendanceBox.Text),
                Convert.ToDouble(GradeBox.Text)
            );

            LoadData();
            Clear_Click(sender, e);
            MessageBox.Show("Данные обновлены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (StudentsGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите студента!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show("Удалить студента?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                db.DeleteStudent(selectedStudentId);
                LoadData();
                Clear_Click(sender, e);
                MessageBox.Show("Студент удален!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void StudentsGrid_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (StudentsGrid.SelectedItem != null)
            {
                DataRowView row = (DataRowView)StudentsGrid.SelectedItem;
                selectedStudentId = Convert.ToInt32(row["Id"]);

                // Заполняем форму
                NameBox.Text = row["FullName"].ToString();
                AttendanceBox.Text = row["Attendance"].ToString();
                GradeBox.Text = row["AvgGrade"].ToString();

                // Выбираем группу в комбобоксе
                string groupName = row["GroupName"].ToString();
                foreach (DataRowView group in GroupCombo.Items)
                {
                    if (group["Name"].ToString() == groupName)
                    {
                        GroupCombo.SelectedItem = group;
                        break;
                    }
                }
            }
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            NameBox.Clear();
            AttendanceBox.Text = "100";
            GradeBox.Text = "4.0";
            GroupCombo.SelectedItem = null;
            selectedStudentId = -1;
        }
    }
}

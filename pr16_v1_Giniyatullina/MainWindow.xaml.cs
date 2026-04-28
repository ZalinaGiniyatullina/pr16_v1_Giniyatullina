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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace pr16_v1_Giniyatullina
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public List<string> student = new List<string>();
        public class StudentInfo
        {
            public string Name { get; set; }
            public string Group { get; set; }
        }

        public List<StudentInfo> studentsWithGroups = new List<StudentInfo>();

        public MainWindow()
        {
            InitializeComponent();
            cmbGroup.SelectedIndex = 0;
            cmbFilter.SelectedIndex = 0;
            cmbSort.SelectedIndex = 0;
        }

        private void add_Click(object sender, RoutedEventArgs e)
        {
            string input = txtInput.Text.Trim();
            if (!string.IsNullOrEmpty(input))
            {
                if (!char.IsUpper(input[0]))
                {
                    MessageBox.Show("Фамилия должна начинаться с заглавной буквы!",
                                    "Ошибка", MessageBoxButton.OK);
                    txtInput.Clear();
                    return;
                }
                if (student.Contains(input))
                {
                    MessageBox.Show($"Фамилия '{input}' уже существует в списке!",
                                    "Ошибка", MessageBoxButton.OK);
                    txtInput.Clear();
                    return;
                }
                student.Add(input);

                string selectedGroup = (cmbGroup.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Не указана";

                studentsWithGroups.Add(new StudentInfo { Name = input, Group = selectedGroup });

                txtInput.Clear();

                ApplyFilterAndSort();
            }
            else
            {
                MessageBox.Show("Введите фамилию!", "Ошибка", MessageBoxButton.OK);
                return;
            }
        }

        private void delete_Click(object sender, RoutedEventArgs e)
        {
            student.Clear();
            studentsWithGroups.Clear();
            dataGrid.ItemsSource = null;
        }

        private void deleteSelected_Click(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is StudentInfo selectedStudent)
            {
                student.Remove(selectedStudent.Name);
                studentsWithGroups.Remove(selectedStudent);

                ApplyFilterAndSort();

                MessageBox.Show($"Студент '{selectedStudent.Name}' удален!", "Удаление", MessageBoxButton.OK);
            }
            else
            {
                MessageBox.Show("Выберите студента для удаления!", "Ошибка", MessageBoxButton.OK);
            }
        }

        private void ApplyFilterAndSort()
        {
            IEnumerable<StudentInfo> filteredList = studentsWithGroups;

            string filterValue = (cmbFilter.SelectedItem as ComboBoxItem)?.Content.ToString();

            if (!string.IsNullOrEmpty(filterValue) && filterValue != "Без фильтра")
            {


                filteredList = filteredList.Where(s => s.Group == filterValue);
            }

            string sortValue = (cmbSort.SelectedItem as ComboBoxItem)?.Content.ToString();

            if (sortValue == "По алфавиту фамилий")
            {
                filteredList = filteredList.OrderBy(s => s.Name);
            }
            else if (sortValue == "По группе")
            {
                filteredList = filteredList.OrderBy(s => s.Group).ThenBy(s => s.Name);
            }

            dataGrid.ItemsSource = filteredList.ToList();
        }

        private void cmbFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilterAndSort();
        }

        private void cmbSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilterAndSort();
        }
    }
}

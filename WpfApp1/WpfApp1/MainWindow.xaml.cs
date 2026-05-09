using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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

namespace WpfApp1
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<Student> students = new List<Student>();

        public MainWindow()
        {
            InitializeComponent();

            dgStudents.ItemsSource = students;
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (txtSurname.Text == "" ||
              cmbGroup.SelectedItem == null ||
              cmbSpeciality.SelectedItem == null ||
               cmbSubject.SelectedItem == null ||
               cmbGrade.SelectedItem == null)
            {
                MessageBox.Show("Введите все данные");
                return;
            }

            Student student = new Student
            {
                Surname = txtSurname.Text,

                Group = ((ComboBoxItem)cmbGroup.SelectedItem)
                .Content.ToString(),

                Subject = ((ComboBoxItem)cmbSubject.SelectedItem)
                .Content.ToString(),

                Grade = ((ComboBoxItem)cmbGrade.SelectedItem)
                .Content.ToString(),
                Speciality = ((ComboBoxItem)cmbSpeciality.SelectedItem)
                .Content.ToString()
            };

            students.Add(student);

            dgStudents.Items.Refresh();

            txtSurname.Clear();
        }

        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            string search = txtSearch.Text.ToLower();

            dgStudents.ItemsSource =
                students.Where(s =>
                s.Surname.ToLower().Contains(search) ||
                s.Subject.ToLower().Contains(search))
                .ToList();
        }

        private void btnRegex_Click(object sender, RoutedEventArgs e)
        {
            string pattern = txtSearch.Text;

            dgStudents.ItemsSource =
                students.Where(s =>
                Regex.IsMatch(s.Surname, pattern))
                .ToList();
        }

        private void btnSortGroup_Click(object sender, RoutedEventArgs e)
        {
            dgStudents.ItemsSource =
                students.OrderBy(s => s.Group)
                .ToList();
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgStudents.SelectedItem is Student selectedStudent)
            {
                students.Remove(selectedStudent);

                dgStudents.ItemsSource = null;
                dgStudents.ItemsSource = students;
            }
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgStudents.SelectedItem is Student selectedStudent)
            {
                selectedStudent.Surname = txtSurname.Text;

                selectedStudent.Group =
                    ((ComboBoxItem)cmbGroup.SelectedItem)
                    .Content.ToString();

                selectedStudent.Subject =
                    ((ComboBoxItem)cmbSubject.SelectedItem)
                    .Content.ToString();

                selectedStudent.Grade =
                    ((ComboBoxItem)cmbGrade.SelectedItem)
                    .Content.ToString();
               
                selectedStudent.Speciality =
                ((ComboBoxItem)cmbSpeciality.SelectedItem)
                .Content.ToString();

                dgStudents.Items.Refresh();

                MessageBox.Show("Данные изменены");
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog saveFileDialog =
                new SaveFileDialog();

            saveFileDialog.Filter =
                "CSV files (*.csv)|*.csv";

            if (saveFileDialog.ShowDialog() == true)
            {
                using (StreamWriter writer =
                    new StreamWriter(saveFileDialog.FileName))
                {
                    foreach (Student student in students)
                    {
                        writer.WriteLine(
                            student.Surname + ";" +
                             student.Group + ";" +
                             student.Speciality + ";" +
                             student.Subject + ";" +
                             student.Grade);
                    }
                }

                MessageBox.Show("Файл сохранен");
            }
        }

        private void btnLoad_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog =
                new OpenFileDialog();

            openFileDialog.Filter =
                "CSV files (*.csv)|*.csv";

            if (openFileDialog.ShowDialog() == true)
            {
                students.Clear();

                string[] lines =
                    File.ReadAllLines(openFileDialog.FileName);

                foreach (string line in lines)
                {
                    string[] data = line.Split(';');

                    students.Add(new Student
                    {
                        Surname = data[0],
                        Speciality = data[2],
                        Subject = data[3],
                        Grade = data[4]
                    });
                }

                dgStudents.ItemsSource = null;
                dgStudents.ItemsSource = students;

                MessageBox.Show("Файл загружен");
            }
        }

        private void btnSortSurname_Click(object sender, RoutedEventArgs e)
        {
            dgStudents.ItemsSource =
                students.OrderBy(s => s.Surname)
                .ToList();
        }

        private void btnReset_Click(object sender, RoutedEventArgs e)
        {
            dgStudents.ItemsSource = students;

        }
    }
}

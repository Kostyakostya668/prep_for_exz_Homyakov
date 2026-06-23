using Microsoft.Win32;
using prepForExz.DbMobed;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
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

namespace prepForExz.Pages
{
    /// <summary>
    /// Логика взаимодействия для EmployeeEditPage.xaml
    /// </summary>
    public partial class EmployeeEditPage : Page
    {
        private Employees editEmployee;
        private Employees currentUser;

        public EmployeeEditPage(Employees employee, Employees user)
        {
            InitializeComponent();

            editEmployee = employee;
            currentUser = user;

            LoadComboBoxes();

            if (editEmployee != null)
            {
                TitleText.Text = "Редактирование сотрудника";
                FillFields();
            }
        }

        private void LoadComboBoxes()
        {
            using (var db = new ModelExEnt())
            {
                StatusBox.ItemsSource = db.Statuses.ToList();
                SpecialtyBox.ItemsSource = db.Specialties.ToList();
            }
        }

        private void FillFields()
        {
            LastNameBox.Text = editEmployee.LastName;
            FirstNameBox.Text = editEmployee.FirstName;
            MiddleNameBox.Text = editEmployee.MiddleName;
            EmailBox.Text = editEmployee.Email;
            LoginBox.Text = editEmployee.Login;
            PasswordBox.Text = editEmployee.Password;
            PhotoPathBox.Text = editEmployee.PhotoPath;

            StatusBox.SelectedValue = editEmployee.StatusID;
            SpecialtyBox.SelectedValue = editEmployee.SpecialtyID;
        }

        private bool ValidateEmployee(Employees employee)
        {
            var contextVal = new ValidationContext(employee);
            var results = new List<System.ComponentModel.DataAnnotations.ValidationResult>();

            bool isValid = Validator.TryValidateObject(
                employee,
                contextVal,
                results,
                true
            );

            if (!isValid)
            {
                string errors = "Ошибки:\n";

                foreach (var error in results)
                {
                    errors += error.ErrorMessage + "\n";
                }

                MessageBox.Show(errors, "Ошибка валидации");
            }

            return isValid;
        }

        private void ChoosePhotoButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp";

            if (dialog.ShowDialog() == true)
            {
                string imagesFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");

                if (!Directory.Exists(imagesFolder))
                    Directory.CreateDirectory(imagesFolder);

                string fileName = Guid.NewGuid().ToString() + System.IO.Path.GetExtension(dialog.FileName);
                string newPath = System.IO.Path.Combine(imagesFolder, fileName);

                File.Copy(dialog.FileName, newPath, true);

                PhotoPathBox.Text = newPath;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            using (var db = new ModelExEnt())
            {
                Employees employee;

                if (editEmployee == null)
                {
                    employee = new Employees();
                }
                else
                {
                    employee = db.Employees.Find(editEmployee.EmployeeID);

                    if (employee == null)
                    {
                        MessageBox.Show("Сотрудник не найден");
                        return;
                    }
                }

                employee.LastName = LastNameBox.Text.Trim();
                employee.FirstName = FirstNameBox.Text.Trim();
                employee.MiddleName = MiddleNameBox.Text.Trim();
                employee.Email = EmailBox.Text.Trim();
                employee.StatusID = StatusBox.SelectedValue == null
                    ? null
                    : (int?)Convert.ToInt32(StatusBox.SelectedValue);

                employee.SpecialtyID = SpecialtyBox.SelectedValue == null
                    ? null
                    : (int?)Convert.ToInt32(SpecialtyBox.SelectedValue);

                employee.Login = LoginBox.Text.Trim();
                employee.Password = PasswordBox.Text.Trim();
                employee.PhotoPath = PhotoPathBox.Text;

                if (editEmployee == null)
                {
                    employee.Role = 1;
                }

                if (!ValidateEmployee(employee))
                {
                    return;
                }

                if (editEmployee == null)
                {
                    db.Employees.Add(employee);
                    MessageBox.Show("Сотрудник добавлен");
                }
                else
                {
                    MessageBox.Show("Сотрудник изменён");
                }

                db.SaveChanges();
            }

            MainWindow.AppFrame.Navigate(new AdminPage(currentUser));
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            LastNameBox.Clear();
            FirstNameBox.Clear();
            MiddleNameBox.Clear();
            EmailBox.Clear();
            LoginBox.Clear();
            PasswordBox.Clear();

            StatusBox.SelectedIndex = -1;
            SpecialtyBox.SelectedIndex = -1;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.AppFrame.GoBack();
        }
    }
}

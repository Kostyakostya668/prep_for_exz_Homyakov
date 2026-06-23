using prepForExz.DbMobed;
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

namespace prepForExz.Pages
{
    /// <summary>
    /// Логика взаимодействия для AdminPage.xaml
    /// </summary>
    public partial class AdminPage : Page
    {
        private Employees currentUser;
        private List<Employees> employees;

        public AdminPage(Employees user)
        {
            InitializeComponent();

            currentUser = user;
            UserNameText.Text = $"{user.LastName} {user.FirstName} {user.MiddleName}";

            SetGreeting();
            LoadStatuses();
            LoadEmployees();
        }

        private void SetGreeting()
        {
            TimeSpan now = DateTime.Now.TimeOfDay;

            if (now >= new TimeSpan(8, 30, 0) && now < new TimeSpan(12, 0, 0))
                GreetingText.Text = "Доброе утро";
            else if (now >= new TimeSpan(12, 0, 0) && now < new TimeSpan(18, 0, 0))
                GreetingText.Text = "Добрый день";
            else if (now >= new TimeSpan(18, 0, 0) && now <= new TimeSpan(19, 50, 0))
                GreetingText.Text = "Добрый вечер";
            else
                GreetingText.Text = "Здравствуйте";
        }

        private void LoadEmployees()
        {
            using (var db = new ModelExEnt())
            {
                employees = db.Employees.ToList();

                EmployeesGrid.ItemsSource = employees;
            }
        }

        private void LoadStatuses()
        {
            StatusFilterBox.Items.Clear();
            StatusFilterBox.Items.Add("Все");

            using (var db = new ModelExEnt())
            {
                foreach (var status in db.Statuses.ToList())
                {
                    StatusFilterBox.Items.Add(status.StatusName);
                }
            }

            StatusFilterBox.SelectedIndex = 0;
        }

        private void ApplyFilters()
        {
            if (employees == null)
                return;

            var result = employees.AsEnumerable();

            string search = SearchBox.Text.Trim().ToLower();

            if (!string.IsNullOrWhiteSpace(search))
            {
                result = result.Where(x =>
                    x.LastName.ToLower().Contains(search) ||
                    x.FirstName.ToLower().Contains(search) ||
                    x.MiddleName.ToLower().Contains(search));
            }

            if (StatusFilterBox.SelectedIndex > 0)
            {
                var selectedStatus = StatusFilterBox.SelectedItem as Statuses;

                if (selectedStatus != null)
                {
                    result = result.Where(x => x.StatusID == selectedStatus.StatusID);
                }
            }

            var list = result.ToList();

            EmployeesGrid.ItemsSource = list;

            if (list.Count == 0)
                MessageBox.Show("Сотрудники не найдены");
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void StatusFilterBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void SortButton_Click(object sender, RoutedEventArgs e)
        {
            EmployeesGrid.ItemsSource = employees.OrderBy(x => x.LastName).ToList();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.AppFrame.Navigate(new EmployeeEditPage(null, currentUser));
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            var selected = EmployeesGrid.SelectedItem as Employees;

            if (selected == null)
            {
                MessageBox.Show("Выберите сотрудника");
                return;
            }

            MainWindow.AppFrame.Navigate(new EmployeeEditPage(selected, currentUser));
        }

        private void EmployeesGrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            EditButton_Click(sender, e);
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var selected = EmployeesGrid.SelectedItem as Employees;

            if (selected == null)
            {
                MessageBox.Show("Выберите сотрудника");
                return;
            }

            if (MessageBox.Show("Удалить сотрудника?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                using (var db = new ModelExEnt())
                {
                    var employee = db.Employees.Find(selected.EmployeeID);

                    if (employee != null)
                    {
                        db.Employees.Remove(employee);
                        db.SaveChanges();
                    }
                }

                LoadEmployees();
            }
        }

        private void ExportButton_Click(object sender, RoutedEventArgs e)
        {
            var list = EmployeesGrid.ItemsSource as IEnumerable<Employees>;

            if (list == null || !list.Any())
            {
                MessageBox.Show("Нет данных для экспорта");
                return;
            }

            var excelApp = new Microsoft.Office.Interop.Excel.Application();
            excelApp.Visible = false;
            excelApp.DisplayAlerts = false;

            var workbook = excelApp.Workbooks.Add();
            var worksheet = workbook.Worksheets[1];

            worksheet.Cells[1, 1] = "Фамилия";
            worksheet.Cells[1, 2] = "Имя";
            worksheet.Cells[1, 3] = "Отчество";
            worksheet.Cells[1, 4] = "Email";
            worksheet.Cells[1, 5] = "Логин";
            worksheet.Cells[1, 6] = "Статус";
            worksheet.Cells[1, 7] = "Специальность";

            int row = 2;

            foreach (var employee in list)
            {
                worksheet.Cells[row, 1] = employee.LastName;
                worksheet.Cells[row, 2] = employee.FirstName;
                worksheet.Cells[row, 3] = employee.MiddleName;
                worksheet.Cells[row, 4] = employee.Email;
                worksheet.Cells[row, 5] = employee.Login;
                worksheet.Cells[row, 6] = employee.StatusID;
                worksheet.Cells[row, 7] = employee.SpecialtyID;

                row++;
            }

            worksheet.Columns.AutoFit();
            excelApp.Visible = true;

            MessageBox.Show("Экспорт в Excel выполнен");
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.AppFrame.Navigate(new AuthPage());
        }
    }
}

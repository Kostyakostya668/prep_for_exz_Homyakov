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
using System.Windows.Threading;

namespace prepForExz.Pages
{
    /// <summary>
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        private int errorCount = 0;
        private string currentCaptcha = "";
        private int blockSeconds = 10;
        private DispatcherTimer timer = new DispatcherTimer();

        public AuthPage()
        {
            InitializeComponent();

            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text.Trim();
            string password = ShowPasswordCheck.IsChecked == true? VisiblePasswordBox.Text.Trim(): PasswordBox.Password.Trim();

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите логин и пароль");
                return;
            }

            if (CaptchaPanel.Visibility == Visibility.Visible)
            {
                if (CaptchaBox.Text != currentCaptcha)
                {
                    MessageBox.Show("CAPTCHA введена неверно");
                    StartBlock();
                    GenerateCaptcha();
                    return;
                }
            }

            using (var db = new ModelExEnt())
            {
                var user = db.Employees.FirstOrDefault(x => x.Login == login && x.Password == password);

                if (user == null)
                {
                    errorCount++;
                    MessageBox.Show("Неверный логин или пароль");

                    if (errorCount >= 1)
                        GenerateCaptcha();

                    if (errorCount >= 2)
                        StartBlock();

                    return;
                }

                errorCount = 0;

                var roleName = user.Roles.RoleName;

                if (roleName == "Admin")
                {
                    MainWindow.AppFrame.Navigate(new Pages.AdminPage(user));
                }
                else
                {
                    MainWindow.AppFrame.Navigate(new StubPage(user));
                }
            }
        }

        private void GenerateCaptcha()
        {
            currentCaptcha = CreateCaptcha(6);
            CaptchaText.Text = currentCaptcha;
            CaptchaBox.Clear();
            CaptchaPanel.Visibility = Visibility.Visible;
        }

        private string CreateCaptcha(int length)
        {
            string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            Random random = new Random();
            StringBuilder result = new StringBuilder();

            for (int i = 0; i < length; i++)
            {
                result.Append(chars[random.Next(chars.Length)]);
            }

            return result.ToString();
        }

        private void StartBlock()
        {
            blockSeconds = 10;
            LoginButton.IsEnabled = false;
            LoginBox.IsEnabled = false;
            PasswordBox.IsEnabled = false;
            VisiblePasswordBox.IsEnabled = false;
            CaptchaBox.IsEnabled = false;

            TimerText.Text = $"Вход заблокирован на {blockSeconds} секунд";
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            blockSeconds--;
            TimerText.Text = $"Вход заблокирован на {blockSeconds} секунд";

            if (blockSeconds <= 0)
            {
                timer.Stop();

                LoginButton.IsEnabled = true;
                LoginBox.IsEnabled = true;
                PasswordBox.IsEnabled = true;
                VisiblePasswordBox.IsEnabled = true;
                CaptchaBox.IsEnabled = true;

                TimerText.Text = "";
            }
        }

        private void ShowPasswordCheck_Checked(object sender, RoutedEventArgs e)
        {
            VisiblePasswordBox.Text = PasswordBox.Password;
            PasswordBox.Visibility = Visibility.Collapsed;
            VisiblePasswordBox.Visibility = Visibility.Visible;
        }

        private void ShowPasswordCheck_Unchecked(object sender, RoutedEventArgs e)
        {
            PasswordBox.Password = VisiblePasswordBox.Text;
            VisiblePasswordBox.Visibility = Visibility.Collapsed;
            PasswordBox.Visibility = Visibility.Visible;
        }
    }
}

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
    /// Логика взаимодействия для StubPage.xaml
    /// </summary>
    public partial class StubPage : Page
    {
        public StubPage(Employees user)
        {
            InitializeComponent();

            UserNameText.Text = $"{user.LastName} {user.FirstName} {user.MiddleName}";
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.AppFrame.Navigate(new AuthPage());
        }
    }
}

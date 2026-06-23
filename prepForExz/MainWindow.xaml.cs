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

namespace prepForExz
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        List<Employees> employees;

        public MainWindow()
        {
            InitializeComponent();
        }

        public void pososi()
        {
            ModelExEnt modelExEnt = new ModelExEnt();

            employees = modelExEnt.Employees.ToList();

            foreach (var item in employees)
            {

            }
        }

    }
}

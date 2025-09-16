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
using System.Windows.Shapes;

namespace Practica04.Windows
{
    /// <summary>
    /// Логика взаимодействия для WindowEmployee.xaml
    /// </summary>
    public partial class WindowEmployee : Window
    {
        public WindowEmployee(Employee employee)
        {
            InitializeComponent();
            _emp = employee;
            UpdateEmployee(_emp);
        }
        private Employee _emp;

        public void UpdateEmployee(Employee employee) 
        {
            using(var db = new PractikBDEntities()) 
            {
                EmployeeImage.Source = Helper.LoadPhoto(db.Employee.Where(x => x.Id == employee.Id).FirstOrDefault().Photo);
                EmployeeFIO.Text = employee.Surname + " " + employee.Name[0] + ". " + employee.Patronymic[0] + ".";
            }
        }

        private void OutButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void EditEmployee_Click(object sender, RoutedEventArgs e)
        {
            WindowEditEmployee windowEditEmployee = new WindowEditEmployee(_emp);
            if(windowEditEmployee.ShowDialog() == true) 
            {
                UpdateEmployee(_emp);
            }
        }
    }
}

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
    /// Логика взаимодействия для WindowAdmin.xaml
    /// </summary>
    public partial class WindowAdmin : Window
    {
        private Employee _employee;
        public WindowAdmin(Employee employee)
        {
            InitializeComponent();
            _employee = employee;
            UpdateDataGrid();
            EmployeeImage.Source = Helper.LoadPhoto(employee.Photo);
            using (var db = new PractikBDEntities()) 
            {
                EmployeeFIO.Text = employee.Surname + " " + employee.Name[0] + ". " + employee.Patronymic[0] + ".";
                HistoryDataGrid.ItemsSource = db.LoginHistory
                    .Include("Employee")
                    .AsNoTracking()
                    .ToList();
            }
        }

        private Employee selectedEmployee;
        public void UpdateDataGrid() 
        {
            using (var db = new PractikBDEntities()) 
            {
                EmployeeImage.Source = Helper.LoadPhoto(db.Employee
                    .Where(i => i.Id == _employee.Id).FirstOrDefault().Photo);
                EmplyeesDataGrid.ItemsSource = db.Employee
                    .Include("Division")
                    .Include("Post")
                    .AsNoTracking()
                    .ToList();
            }
        }

        private void EditEmploey_Click(object sender, RoutedEventArgs e)
        {
            selectedEmployee = EmplyeesDataGrid.SelectedItem as Employee;
            if (selectedEmployee != null) 
            {
                WindowEditEmployee windowEditEmployee = new WindowEditEmployee(selectedEmployee);
                if (windowEditEmployee.ShowDialog() == true)
                {
                    UpdateDataGrid();
                }
            }
        }

        private void AddEmployee_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new WindowAddNewEmployee();
            if (addWindow.ShowDialog() == true)
            {
                UpdateDataGrid();
            }
        }

        private void EmployeeStart_TextChanged(object sender, TextChangedEventArgs e)
        {
            using (var db = new PractikBDEntities()) 
            {
                HistoryDataGrid.ItemsSource = db.LoginHistory.Include("Employee").Where(x => x.Employee.Surname.StartsWith(EmployeeStart.Text)).ToList();
            }
        }

        private void OutButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}

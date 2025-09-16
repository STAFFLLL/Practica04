using LoginLibrary;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations;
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
using System.Windows.Shapes;
using Path = System.IO.Path;

namespace Practica04.Windows
{
    public partial class WindowEditEmployee : Window
    {
        public WindowEditEmployee(Employee employee)
        {
            InitializeComponent();
            using (var db = new PractikBDEntities()) 
            {
                PostsComboBox.ItemsSource = db.Post.ToList();
                DivisionsComboBox.ItemsSource = db.Division.ToList();
                PostsComboBox.SelectedItem = db.Employee.Where(x => x.Id == employee.Id).FirstOrDefault().Post;
                DivisionsComboBox.SelectedItem = db.Employee.Where(x => x.Id == employee.Id).FirstOrDefault().Division;
            }
                
            RegSurname.Text = employee.Surname;
            RegName.Text = employee.Name;
            RegPatronymic.Text = employee.Patronymic;
            RegPassportSeries.Text = employee.SeriesAndNumber.Remove(4, 6);
            RegPassportNumber.Text = employee.SeriesAndNumber.Remove(0, 4);
            RegNumberTel.Text = employee.PhoneNumber;
            RegEmail.Text = employee.Email;
            RegLogin.Text = employee.Login;
            _employee = employee;

            if (string.IsNullOrEmpty(employee.Photo))
            {
                photo = employee.Photo;
                EmployeeImage.Source = Helper.LoadPhoto(photo);
            }

        }

        private Employee _employee;


        private void ShowPassword_Click(object sender, RoutedEventArgs e)
        {
            if (RegPassword.Visibility == Visibility.Visible)
            {
                string pw = RegPassword.Password;
                RegPassword.Visibility = Visibility.Hidden;
                RegVisiblePassword.Visibility = Visibility.Visible;
                RegVisiblePassword.Text = pw;
            }
            else
            {
                string pw = RegVisiblePassword.Text;
                RegVisiblePassword.Visibility = Visibility.Hidden;
                RegPassword.Visibility = Visibility.Visible;
                RegPassword.Password = pw;
            }
        }

        private string photo;
        private void SetPhotoBUtton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Выбор фото профиля";
            openFileDialog.Multiselect = false;
            openFileDialog.Filter = "Изображения (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    var file = new FileInfo(openFileDialog.FileName);
                    string projectImagesPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");

                    if (!Directory.Exists(projectImagesPath))
                    {
                        Directory.CreateDirectory(projectImagesPath);
                    }

                    photo = file.Name;
                    string destinationPath = Path.Combine(projectImagesPath, file.Name);

                    File.Copy(openFileDialog.FileName, destinationPath, true);
                    EmployeeImage.Source = Helper.LoadPhoto(photo);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void RegSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(RegSurname.Text) && string.IsNullOrEmpty(RegName.Text)
                && string.IsNullOrEmpty(RegPatronymic.Text) && string.IsNullOrEmpty(RegPassportSeries.Text)
                && string.IsNullOrEmpty(RegPassportNumber.Text) && string.IsNullOrEmpty(RegEmail.Text)
                && string.IsNullOrEmpty(RegPassword.Password) && string.IsNullOrEmpty(RegLogin.Text)
                && PostsComboBox.SelectedItem == null && DivisionsComboBox.SelectedItem == null
                && string.IsNullOrEmpty(photo))
            {
                MessageBox.Show("Заполните все поля!");
            }
            else
            {
                if (LoginHelper.СheckMail(RegEmail.Text) && LoginHelper.Check_login(RegLogin.Text)
                    && LoginHelper.Check_password(RegPassword.Password))
                {
                    try
                    {
                        using (var db = new PractikBDEntities())
                        {
                            var editEmployer = db.Employee.Include("AccessRight").FirstOrDefault(x => x.Id == _employee.Id);
                            editEmployer.Surname = RegSurname.Text;
                            editEmployer.Name = RegName.Text;
                            editEmployer.Patronymic = RegPatronymic.Text;
                            editEmployer.SeriesAndNumber = RegPassportSeries.Text + RegPassportNumber.Text;
                            editEmployer.Email = RegEmail.Text;
                            editEmployer.IdPost = (PostsComboBox.SelectedItem as Post).Id;
                            editEmployer.IdDivision = (DivisionsComboBox.SelectedItem as Division).Id;
                            editEmployer.PhoneNumber = RegNumberTel.Text;
                            editEmployer.Photo = photo;
                            editEmployer.Login = RegLogin.Text;

                            editEmployer.AccessRight.Login = RegLogin.Text;
                            editEmployer.AccessRight.Password = Cryptographer.HashPassword(RegPassword.Password);
                            db.AccessRight.AddOrUpdate(editEmployer.AccessRight);
                            db.Employee.AddOrUpdate(editEmployer);
                            db.SaveChanges();
                            this.DialogResult = true;
                        }
                        MessageBox.Show("Успешно!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void RegClear_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}

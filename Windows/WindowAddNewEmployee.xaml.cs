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
    /// <summary>
    /// Логика взаимодействия для WindowAddNewEmployee.xaml
    /// </summary>
    public partial class WindowAddNewEmployee : Window
    {
        public WindowAddNewEmployee()
        {
            InitializeComponent();
            using (var db = new PractikBDEntities()) 
            {
                DivisionsComboBox.ItemsSource = db.Division.ToList();
                PostsComboBox.ItemsSource = db.Post.ToList();
            }
        }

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

        private void RegClear_Click(object sender, RoutedEventArgs e)
        {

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
                    AccessRight accessRight = new AccessRight();
                    accessRight.Login = RegLogin.Text;
                    accessRight.Password = Cryptographer.HashPassword(RegPassword.Password);

                    Employee newEmployee = new Employee();
                    newEmployee.Surname = RegSurname.Text;
                    newEmployee.Name = RegName.Text;
                    newEmployee.Patronymic = RegPatronymic.Text;
                    newEmployee.SeriesAndNumber = RegPassportSeries.Text + RegPassportNumber.Text;
                    newEmployee.Email = RegEmail.Text;
                    newEmployee.IdPost = (PostsComboBox.SelectedItem as Post).Id;
                    newEmployee.IdDivision = (DivisionsComboBox.SelectedItem as Division).Id;
                    newEmployee.PhoneNumber = RegNumberTel.Text;
                    newEmployee.Photo = photo;
                    newEmployee.Login = RegLogin.Text;

                    try
                    {
                        using (var db = new PractikBDEntities())
                        {
                            db.AccessRight.Add(accessRight);
                            db.Employee.Add(newEmployee);
                            db.SaveChanges();

                            // Устанавливаем DialogResult в true при успешном сохранении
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

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}

using Microsoft.Win32;
using Practica04.Windows;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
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
using Path = System.IO.Path;
using LoginLibrary;
using Practica04.Windows.WindowCustomer;

namespace Practica04
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            LoadingView();
        }

        private Employee loginUser;

        public void LoadingView() 
        {
            using (var db = new PractikBDEntities()) 
            {
                PostsComboBox.ItemsSource = db.Post.ToList();
                DivisionsComboBox.ItemsSource = db.Division.ToList();
            }
        }

        private void AvtClear_Click(object sender, RoutedEventArgs e)
        {
            AvtLogin.Text = string.Empty;
            PasswordAvt.Password = string.Empty;
            VisiblePassword.Text = string.Empty;
        }

        private void AvtEnter_Click(object sender, RoutedEventArgs e)
        {
            using (var db = new PractikBDEntities()) 
            {
                if (AvtLogin.Text != string.Empty && PasswordAvt.Password != string.Empty)
                {
                    loginUser = db.Employee.Where(x => x.Login == AvtLogin.Text).FirstOrDefault();
                    if (loginUser != null) 
                    {
                        if (!Cryptographer.VerifyPassword(PasswordAvt.Password, loginUser.AccessRight.Password))
                        {
                            MessageBox.Show("Пароль не верен!");
                            return;
                        }
                        db.LoginHistory.Add(
                            new LoginHistory()
                            {
                                DateAndTime = DateTime.Now,
                                IdEmployee = loginUser.Id
                            });
                        db.SaveChanges();
                        switch (loginUser.IdPost)
                        {
                            case 1:
                                WindowEmployee windowEmployee = new WindowEmployee(loginUser);
                                windowEmployee.Show();
                                this.Close();
                                break;
                            case 2:
                                WindowAdmin windowAdmin = new WindowAdmin(loginUser);
                                windowAdmin.Show();
                                this.Close();
                                break;
                            default:
                                MessageBox.Show("Ошибка");
                                break;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Пользователь не найден");
                    }
                }
                else
                {
                    MessageBox.Show("Заполните все данные!");
                }
            }
        }

        private void ShowPassword_Click(object sender, RoutedEventArgs e)
        {
            if (PasswordAvt.Visibility == Visibility.Visible)
            {
                string pw = PasswordAvt.Password;
                PasswordAvt.Visibility = Visibility.Hidden;
                VisiblePassword.Visibility = Visibility.Visible;
                VisiblePassword.Text = pw;
            }
            else
            {
                string pw = VisiblePassword.Text;
                VisiblePassword.Visibility = Visibility.Hidden;
                PasswordAvt.Visibility = Visibility.Visible;
                PasswordAvt.Password = pw;
            }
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
            RegSurname.Text = string.Empty;
            RegName.Text = string.Empty;
            RegPatronymic.Text = string.Empty;
            RegPassportNumber.Text = string.Empty;
            RegPassportSeries.Text = string.Empty;
            RegPassword.Password = string.Empty;
            VisiblePassword.Text = string.Empty;
            RegNumberTel.Text = string.Empty;
            RegEmail.Text = string.Empty;
            RegLogin.Text = string.Empty;
            photo = string.Empty;
            UserImage.Source = null;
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
                    UserImage.Source = Helper.LoadPhoto(photo);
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

                    using (var db = new PractikBDEntities())
                    {
                        if (db.Employee.Any(l => l.Login == RegLogin.Text))
                        {
                            MessageBox.Show("Данный пользователь уже зарегистрирован!");
                            return;
                        }
                        db.AccessRight.Add(accessRight);
                        db.Employee.Add(newEmployee);
                        db.SaveChanges();
                    }
                    MessageBox.Show("Успешно!");
                }
            }
        }

        private void GoToCustomerWindow_Click(object sender, RoutedEventArgs e)
        {
            AuthorizationWindow authorizationWindow = new AuthorizationWindow();
            authorizationWindow.Show();
            this.Close();
        }
    }
}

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
using LoginLibrary;

namespace Practica04.Windows.WindowCustomer
{
    /// <summary>
    /// Логика взаимодействия для AuthorizationWindow.xaml
    /// </summary>
    public partial class AuthorizationWindow : Window
    {
        public AuthorizationWindow()
        {
            InitializeComponent();
            LoadView();
        }

        public void LoadView() 
        {
            try
            {
                using (var db = new PractikBDEntities())
                {
                    GenderComboBox.ItemsSource = db.Gender.ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ShowAuthPassword_Click(object sender, RoutedEventArgs e)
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
        }

        private void ShowRegPassword_Click(object sender, RoutedEventArgs e)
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

        private void RegSave_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(RegNumberTel.Text) 
                && BirthDateDatePicker.SelectedDate != null
                && GenderComboBox.SelectedItem != null
                && LoginHelper.Check_login(RegLogin.Text)
                && LoginHelper.Check_password(RegPassword.Password)
                && !string.IsNullOrEmpty(RegNameTextBox.Text)
                && !string.IsNullOrEmpty(RegSurnameTextBox.Text)
                && !string.IsNullOrEmpty(RegPatronymicTextBox.Text)
                /*&& !string.IsNullOrEmpty(StreetTextBox.Text)
                && !string.IsNullOrEmpty(HouseTextBox.Text)
                && !string.IsNullOrEmpty(RoomTextBox.Text)*/
                && LoginHelper.СheckMail(RegEmailTextBox.Text))
            {
                    Customer customer = new Customer()
                    {
                        Surname = RegSurnameTextBox.Text,
                        Name = RegNameTextBox.Text,
                        Patronymic = RegPatronymicTextBox.Text,
                        Email = RegEmailTextBox.Text,
                        BirthDate = BirthDateDatePicker.SelectedDate.Value.Date,
                        Login = RegLogin.Text,
                        Password = Cryptographer.HashPassword(RegPassword.Password),
                        PhoneNumber = RegNumberTel.Text,
                        IdGender = (GenderComboBox.SelectedItem as Gender).Id,
                    };

                    using (var db = new PractikBDEntities())
                    {
                        db.Customer.Add(customer);
                        db.SaveChanges();
                    }

                    int entrance = int.TryParse(EntranceTextBox.Text, out int parsedEntrance) ? parsedEntrance : 0;
                    int floor = int.TryParse(FloorTextBox.Text, out int parsedFloor) ? parsedFloor : 0;

                    Address address = new Address()
                    {
                        Street = StreetTextBox.Text,
                        HouseNumber = HouseTextBox.Text,
                        RoomNumber = RoomTextBox.Text,
                        EntranceNumber = entrance,
                        FloorNumber = floor,
                        IdCustomer = customer.Id,
                    };
                    using (var db = new PractikBDEntities())
                    {
                        db.Address.Add(address);
                        db.SaveChanges();
                    }
                    MessageBox.Show("Успешно", "Система", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Заполните все поля!", "Система", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            using (var db = new PractikBDEntities())
            {
                if (AvtLogin.Text != string.Empty && PasswordAvt.Password != string.Empty)
                {
                    App.CurrentUser = db.Customer.Where(x => x.Login == AvtLogin.Text).FirstOrDefault();
                    if (App.CurrentUser != null)
                    {
                        if (!Cryptographer.VerifyPassword(PasswordAvt.Password, App.CurrentUser.Password))
                        {
                            MessageBox.Show("Пароль не верен!");
                            return;
                        }
                        MainCustimerWindow mainCustimerWindow = new MainCustimerWindow();
                        mainCustimerWindow.Show();
                        this.Close();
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

        private void RegNumberTel_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            foreach (char c in e.Text)
            {
                if (!char.IsDigit(c))
                {
                    e.Handled = true;
                    return;
                }
            }
        }
    }
}

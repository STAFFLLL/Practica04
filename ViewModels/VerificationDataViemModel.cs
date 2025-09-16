using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Office.Interop.Word;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Entity.Migrations;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Word = Microsoft.Office.Interop.Word;
using System.Windows;
using System.Windows.Input;
using System.IO;
using Jurnal;

namespace Practica04.ViewModels
{
    internal class VerificationDataViemModel : INotifyPropertyChanged
    {
        private readonly PractikBDEntities db = new PractikBDEntities();
        private Address addressCurrent; 
        private bool _changeData = true;
        private string _surname;
        private string _name;
        private string _patronymic;
        private string _email;
        private DateTime _birthDate;
        private string _phoneNumber;
        private string _street;
        private string _house;
        private string _room;
        private string _entrance;
        private string _floor;
        private string _contentButton;
        private decimal _totalAmount;

        public VerificationDataViemModel() 
        {   
            OnClickChangeData = new RelayCommand(ClickChangeData);
            OnClickPlaceOrder = new RelayCommand(ClickPlaceOrder);
            ContentButton = "Редактировать";

            addressCurrent = db.Address.Where(c => c.IdCustomer == App.CurrentUser.Id).FirstOrDefault();
            Surname = App.CurrentUser.Surname;
            Name = App.CurrentUser.Name;
            Patronymic = App.CurrentUser.Patronymic;
            Email = App.CurrentUser.Email;
            BirthDate = App.CurrentUser.BirthDate;
            PhoneNumber = App.CurrentUser.PhoneNumber;
            Street = addressCurrent.Street;
            House = addressCurrent.HouseNumber;
            Room = addressCurrent.HouseNumber;
            Entrance = addressCurrent.EntranceNumber.ToString();
            Floor = addressCurrent.FloorNumber.ToString();

            WeakReferenceMessenger.Default.Register<DataMessage>(this, (recipient, message) =>
            {
                TotalAmount = message.Value;
            });
        }

        public ICommand OnClickPlaceOrder { get; }
        public ICommand OnClickChangeData { get; }


        public bool ChangeData 
        {
            get { return _changeData; }
            set 
            { 
                _changeData = value;
                OnPropertyChanged(nameof(ChangeData));
            }
        }

        public string ContentButton 
        {
            get { return _contentButton; }
            set 
            {
                _contentButton = value;
                OnPropertyChanged(nameof(ContentButton));
            }
        }
        public string Name
        {
            get => _name;
            set
            {
                _name = value;
                OnPropertyChanged(nameof(Name));
            }
        }
        public string Surname 
        { 
            get => _surname; 
            set 
            {
                _surname = value;
                OnPropertyChanged(nameof(Surname));
            }
        }
        public string Patronymic 
        { 
            get => _patronymic; 
            set 
            {
                _patronymic = value;
                OnPropertyChanged(nameof(Patronymic));
            }
        }
        public string Email 
        { 
            get => _email; 
            set 
            {
                _email = value;
                OnPropertyChanged(nameof(Email));
            } 
        }
        public DateTime BirthDate 
        {
            get 
            {
                return _birthDate;
            }
            set 
            {
                _birthDate = value;
                OnPropertyChanged(nameof(BirthDate));
            }
        }
        public string Street 
        { 
            get => _street; 
            set 
            {
                _street = value;
                OnPropertyChanged(nameof(Street));
            }
        }
        public string House 
        { 
            get => _house;
            set 
            {
                _house = value; 
                OnPropertyChanged(nameof(House));
            } 
        }
        public string Room 
        { 
            get => _room;
            set 
            {
                if (CheckInput(value))
                {
                    _room = value;
                    OnPropertyChanged(nameof(Room));
                }
                
            }
        }
        public string Entrance 
        { 
            get => _entrance;
            set 
            {
                if (CheckInput(value)) 
                {
                    _entrance = value;
                    OnPropertyChanged(nameof(Entrance));
                }
            } 
        }
        public string Floor 
        { 
            get => _floor; 
            set 
            {
                if (CheckInput(value))
                {
                    _floor = value;
                    OnPropertyChanged(nameof(Floor));
                }
            } 
        }

        public string PhoneNumber 
        { 
            get => _phoneNumber;
            set 
            {
                if (CheckInput(value)) 
                {
                    _phoneNumber = value;
                    OnPropertyChanged(nameof(PhoneNumber));
                }
            } 
        }

        public decimal TotalAmount
        {
            get => _totalAmount;
            set 
            {
                _totalAmount = value;
                OnPropertyChanged(nameof(TotalAmount));
            }
        }

        private bool CheckInput(string value)
        {
            foreach (var item in value)
            {
                if (!char.IsDigit(item))
                {
                    return false;
                }
            }
            return true;
        }


        private void GenerateReceipt(List<CartItem> cartItems, decimal totalAmount)
        {
            try
            {
                string templatePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Templates", "ReceiptTemplate.docx");

                string tempPath = Path.Combine(Path.GetTempPath(), $"Receipt_{DateTime.Now:yyyyMMddHHmmss}.docx");
                File.Copy(templatePath, tempPath, true);

                var wordApp = new Word.Application();
                var document = wordApp.Documents.Open(tempPath);

                Word.Table table = document.Tables[1];
                foreach (var item in cartItems)
                {
                    Word.Row newRow = table.Rows.Add();
                    newRow.Cells[1].Range.Text = item.Product.Name;
                    newRow.Cells[2].Range.Text = item.Quantity.ToString();
                    newRow.Cells[3].Range.Text = (item.Product.Cost * item.Quantity).ToString("C2");
                }

                if (document.Bookmarks.Exists("TotalAmount"))
                {
                    Word.Range range = document.Bookmarks["TotalAmount"].Range;
                    range.Text = totalAmount.ToString("C2");
                    document.Bookmarks.Add("TotalAmount", range);
                }

                string savePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                                             $"Чек_{DateTime.Now:yyyyMMddHHmmss}.docx");
                document.SaveAs2(savePath);
                document.Close();
                wordApp.Quit();
                try
                {
                    EmailHelper.SendMessageWithAttachment(App.CurrentUser.Email, "Электронный чек", "Спасибо за покупку", savePath);
                }
                catch (Exception)
                {
                    MessageBox.Show("Ошибка, возможна отправка сообщений не настроена!");
                }
                
                
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании чека: {ex.Message}");
            }
        }

        private void ClickPlaceOrder()
        {
            try
            {
                if (ContentButton == "Сохранить")
                {
                    MessageBox.Show("Сохраните изменения данных!", "Система", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    // Создаем заказ
                    Order newOrder = new Order()
                    {
                        IdCustomer = App.CurrentUser.Id,
                        TotalAmount = _totalAmount,
                    };
                    db.Order.Add(newOrder);
                    db.SaveChanges();

                    // Получаем элементы корзины из БД
                    var cart = db.ShoppingCart.FirstOrDefault(c => c.IdCustomer == App.CurrentUser.Id);
                    var cartItems = cart?.CartItem.ToList();

                    if (cartItems != null && cartItems.Any())
                    {
                        // Создаем элементы заказа
                        List<OrderItem> orderItems = new List<OrderItem>();
                        foreach (var item in cartItems)
                        {
                            orderItems.Add(new OrderItem()
                            {
                                IdOrder = newOrder.Id,
                                IdProduct = item.IdProduct,
                                Quantity = item.Quantity,
                                UnitPrice = item.Product.Cost
                            });
                        }
                        db.OrderItem.AddRange(orderItems);

                        // Генерируем чек перед очисткой корзины
                        GenerateReceipt(cartItems, _totalAmount);

                        // Удаляем из БД
                        db.CartItem.RemoveRange(cartItems);
                        db.SaveChanges();

                        // Отправляем сообщение для обновления UI
                        WeakReferenceMessenger.Default.Send(new ClearCartMessage());

                        MessageBox.Show("Спасибо!\nВаш заказ оформлен\nЧек сохранен в документы");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Система", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClickChangeData() 
        {
            if (ContentButton == "Редактировать")
            {
                ChangeData = false;
                ContentButton = "Сохранить";
            }
            else 
            {
                if (!string.IsNullOrEmpty(Surname) && !string.IsNullOrEmpty(Name)
                    && !string.IsNullOrEmpty(Patronymic) && !string.IsNullOrEmpty(Email)
                    && !string.IsNullOrEmpty(Street) && !string.IsNullOrEmpty(House)
                    && !string.IsNullOrEmpty(House) && !string.IsNullOrEmpty(Entrance)
                    && !string.IsNullOrEmpty(Floor))
                {
                    App.CurrentUser.Surname = Surname;
                    App.CurrentUser.Name = Name;
                    App.CurrentUser.Patronymic = Patronymic;
                    App.CurrentUser.Email = Email;
                    App.CurrentUser.BirthDate = BirthDate;
                    App.CurrentUser.PhoneNumber = PhoneNumber;
                    addressCurrent.Street = Street;
                    addressCurrent.HouseNumber = House;
                    addressCurrent.RoomNumber = Room;
                    addressCurrent.EntranceNumber = int.TryParse(Entrance, out int entrance) ? entrance : new int();
                    addressCurrent.FloorNumber = int.TryParse(Floor, out int floor) ? floor : new int();
                    db.Customer.AddOrUpdate(App.CurrentUser);
                    db.Address.AddOrUpdate(addressCurrent);
                    db.SaveChanges();
                    MessageBox.Show("Изменения сохранены!", "Система", MessageBoxButton.OK, MessageBoxImage.Information);
                    ContentButton = "Редактировать";
                }
                else
                {
                    MessageBox.Show("Запоните все поля!\nЕсли поле пусто то установите 0");
                    return;
                }
                
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

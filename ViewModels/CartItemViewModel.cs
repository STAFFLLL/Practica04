using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace Practica04.ViewModels
{
    public class CartItemViewModel : INotifyPropertyChanged
    {
        private readonly PractikBDEntities _db;
        private CartItem _cartItem;
        private ObservableCollection<string> _images;
        public Product Product { get; }
        private int _currentImageIndex;

        public CartItemViewModel(CartItem cartItem, PractikBDEntities db)
        {
            _cartItem = cartItem;
            _db = db;
            Product = cartItem.Product;
            Images = new ObservableCollection<string>();

            LoadImages();
            NextImageCommand = new RelayCommand(OnNextImage);
            PrevImageCommand = new RelayCommand(OnPrevImage);

            IncreaseQuantityCommand = new RelayCommand(() => Quantity++);
            DecreaseQuantityCommand = new RelayCommand(() =>
            {
                if (Quantity > 1)
                {
                    Quantity--;
                }
                else
                {
                    var result = MessageBox.Show("Удалить товар\r\nВы точно хотите удалить выбранный товар? Отменить данное действие будет невозможно.",
                        "", MessageBoxButton.YesNo, MessageBoxImage.Question);
                    switch (result)
                    {
                        case MessageBoxResult.None:
                            break;
                        case MessageBoxResult.Yes:
                            RemoveItem();
                            break;
                        case MessageBoxResult.No:
                            break;
                        default:
                            break;
                    }
                }
            });
            RemoveItemCommand = new RelayCommand(RemoveItem);
        }

        public int Quantity
        {
            get => _cartItem.Quantity;
            set
            {
                if (value != _cartItem.Quantity)
                {
                    _cartItem.Quantity = value;
                    _db.SaveChanges();
                    OnPropertyChanged(nameof(Quantity));
                    OnPropertyChanged(nameof(TotalPrice));
                    QuantityChanged?.Invoke(this); 
                }
            }
        }

        private void LoadImages()
        {
            var ListImages = _db.ProductPhoto
                .Where(pp => pp.IdProduct == Product.Id).ToList();
            var images = ListImages
                .Select(pp => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images//ImageProduct",
                string.IsNullOrEmpty(pp.Photo) ? "zaglushka.png" : pp.Photo))
                .Where(File.Exists)
                .ToList();

            Images = new ObservableCollection<string>(images);
            _currentImageIndex = 0;
        }

        private void OnNextImage()
        {
            if (Images.Count == 0) return;
            _currentImageIndex = (_currentImageIndex + 1) % Images.Count;
            OnPropertyChanged(nameof(CurrentImage));
            OnPropertyChanged(nameof(ImageCounter));
        }

        private void OnPrevImage()
        {
            if (Images.Count == 0) return;
            _currentImageIndex = (_currentImageIndex - 1 + Images.Count) % Images.Count;
            OnPropertyChanged(nameof(CurrentImage));
            OnPropertyChanged(nameof(ImageCounter));
        }

        public ObservableCollection<string> Images
        {
            get => _images;
            private set
            {
                _images = value;
                OnPropertyChanged(nameof(Images));
                OnPropertyChanged(nameof(CurrentImage));
                OnPropertyChanged(nameof(ImageCounter));
            }
        }

        public string CurrentImage => Images?.Count > 0 ? Images[_currentImageIndex] : null;
        public string ImageCounter => Images?.Count > 0 ? $"{_currentImageIndex + 1}/{Images.Count}" : "0/0";


        public decimal TotalPrice => Product.Cost * Quantity;

        public event Action<CartItemViewModel> ItemRemoved;
        public event Action<CartItemViewModel> QuantityChanged;

        public ICommand IncreaseQuantityCommand { get; }
        public ICommand DecreaseQuantityCommand { get; }
        public ICommand NextImageCommand { get; }
        public ICommand PrevImageCommand { get; }
        public ICommand RemoveItemCommand { get; }

        private void RemoveItem()
        {
            ItemRemoved?.Invoke(this);
              _db.CartItem.Remove(_cartItem);
                _db.SaveChanges();     
        }

        public void Cleanup()
        {
            ItemRemoved = null;
            QuantityChanged = null;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
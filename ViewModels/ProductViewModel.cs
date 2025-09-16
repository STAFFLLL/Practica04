using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace Practica04.ViewModels
{
    public class ProductViewModel : INotifyPropertyChanged
    {
        private readonly PractikBDEntities _db;
        private ObservableCollection<string> _images;
        private int _currentImageIndex;
        private bool _isSelected;

        public bool EnableButton {  get; set; }
        public Product Product { get; }

        public ProductViewModel(Product product, PractikBDEntities db)
        {
            Product = product;
            EnableButton = true;
            _db = db;
            Images = new ObservableCollection<string>();
            LoadImages();

            NextImageCommand = new RelayCommand(OnNextImage);
            PrevImageCommand = new RelayCommand(OnPrevImage);
            SelectProductCommand = new RelayCommand(OnSelectProduct);
            AddToCartCommand = new RelayCommand(AddToCart);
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

        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                _isSelected = value;
                OnPropertyChanged(nameof(IsSelected));
            }
        }

        public ICommand NextImageCommand { get; }
        public ICommand PrevImageCommand { get; }
        public ICommand SelectProductCommand { get; }
        public ICommand OpenSocialNetwork { get; }
        public ICommand AddToCartCommand { get; }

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

        private void OnSelectProduct()
        {
            IsSelected = true;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void AddToCart()
        {
            var cart = _db.ShoppingCart.FirstOrDefault(c => c.IdCustomer == App.CurrentUser.Id);

            if (cart == null)
            {
                cart = new ShoppingCart { IdCustomer = App.CurrentUser.Id };
                _db.ShoppingCart.Add(cart);
                _db.SaveChanges();
            }

            var existingItem = cart.CartItem.FirstOrDefault(ci => ci.IdProduct == Product.Id);

            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                cart.CartItem.Add(new CartItem
                {
                    IdProduct = Product.Id,
                    Quantity = 1
                });
            }

            _db.SaveChanges();
            IsInCart = true;
            EnableButton = false;
            OnPropertyChanged(nameof(EnableButton));

        }

        private bool _isInCart;
        public bool IsInCart
        {
            get => _isInCart;
            set
            {
                _isInCart = value;
                OnPropertyChanged(nameof(IsInCart));
                OnPropertyChanged(nameof(ButtonText));
                OnPropertyChanged(nameof(ButtonBackground));
            }
        }

        public string ButtonText => IsInCart ? "В корзине" : "В корзину";
        public string ButtonBackground => IsInCart ? "#4CAF50" : "#FF64B0FF"; // Зеленый для "В корзине", синий для "В корзину"
    }
}
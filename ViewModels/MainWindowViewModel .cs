using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using Practica04.Windows.WindowCustomer;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace Practica04.ViewModels
{
    public class MainWindowViewModel : ObservableObject, INotifyPropertyChanged
    {
        private readonly PractikBDEntities _db = new PractikBDEntities();
        private ObservableCollection<ProductViewModel> _products;
        private bool _showCategories = true;
        private bool _showProducts = false;
        private bool _showShoppingCart = false;
        private List<CartItem> cartItems;

        public MainWindowViewModel()
        {
            Categories = new ObservableCollection<Category>(_db.Category.ToList());
            Products = new ObservableCollection<ProductViewModel>();
            CartItems = new ObservableCollection<CartItemViewModel>();

            ClickPlaceOrder = new RelayCommand(OnClickPlaceOrder);
            CategoryClickCommand = new RelayCommand<Category>(OnCategoryClicked);
            BackCommand = new RelayCommand(OnBackClicked);
            ClickVK = new RelayCommand(OnVKClick);
            ClickTG = new RelayCommand(OnTGClick);
            ClickShoppingCart = new RelayCommand(OnClickShoppingCart);

            ResetViewStates();
            ShowCategories = true;
            WeakReferenceMessenger.Default.Register<ClearCartMessage>(this, (recipient, message) =>
            {
                foreach (var item in CartItems.ToList())
                {
                    item.Cleanup();
                    CartItems.Remove(item);
                }
                UpdateCartTotal();
            });
        }


        public ICommand CategoryClickCommand { get; }
        public ICommand BackCommand { get; }
        public ICommand ClickVK { get; }
        public ICommand ClickTG { get; }
        public ICommand ClickShoppingCart { get; }
        public ICommand ClickPlaceOrder { get; }
         
        public ObservableCollection<Category> Categories { get; }
        public ObservableCollection<ProductViewModel> Products
        {
            get => _products;
            set
            {
                _products = value;
                OnPropertyChanged(nameof(Products));
            }
        }

        private ObservableCollection<CartItemViewModel> _cartItems;
        public ObservableCollection<CartItemViewModel> CartItems
        {
            get => _cartItems;
            set
            {
                _cartItems = value;
                OnPropertyChanged(nameof(CartItems));
                OnPropertyChanged(nameof(CartTotal));
            }
        }

        public decimal CartTotal
        {
            get
            {
                decimal total = CartItems?.Sum(item => item.Product.Cost * item.Quantity) ?? 0;
                return total;
            }
        }

        public bool ShowCategories
        {
            get => _showCategories;
            set
            {
                _showCategories = value;
                OnPropertyChanged(nameof(ShowCategories));
            }
        }

        public bool ShowProducts
        {
            get => _showProducts;
            set
            {
                _showProducts = value;
                OnPropertyChanged(nameof(ShowProducts));
            }
        }

        public bool ShowShoppingCart
        {
            get => _showShoppingCart;
            set
            {
                _showShoppingCart = value;
                OnPropertyChanged(nameof(ShowShoppingCart));
            }
        }

        private void ResetViewStates()
        {
            ShowCategories = false;
            ShowProducts = false;
            ShowShoppingCart = false;
        }

        private void LoadCartItems()
        {
            if (App.CurrentUser == null) return;
            var cart = _db.ShoppingCart.FirstOrDefault(c => c.IdCustomer == App.CurrentUser.Id);
            if (cart != null)
            {
                var items = cart.CartItem.Select(ci =>
                {
                    var itemVM = new CartItemViewModel(ci, _db);
                    itemVM.ItemRemoved += OnCartItemRemoved;
                    itemVM.QuantityChanged += OnQuantityChanged;
                    return itemVM;
                }).ToList();

                CartItems = new ObservableCollection<CartItemViewModel>(items);
                UpdateCartTotal();
            }
        }
        /// <summary>
        /////////////////////////////////////////////////////
        /// </summary>
        private void OnClickPlaceOrder() 
        {
            if (CartTotal == 0) 
            {
                MessageBox.Show("Корзина пустая!\nВыберите товары из каталога", "Система", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            DataVerificationWindow1xaml dataVerificationWindow1Xaml = new DataVerificationWindow1xaml();
            WeakReferenceMessenger.Default.Send(new DataMessage(CartTotal));
            dataVerificationWindow1Xaml.ShowDialog();
        }
        private void OnQuantityChanged(CartItemViewModel item)
        {
            UpdateCartTotal();
        }


        private void OnCartItemRemoved(CartItemViewModel removedItem)
        {
            if (CartItems.Contains(removedItem))
            {
                CartItems.Remove(removedItem);
                removedItem.Cleanup();
                UpdateCartTotal();
            }
        }

        private void UpdateCartTotal()
        {
            OnPropertyChanged(nameof(CartTotal));
        }

        private void OnClickShoppingCart()
        {
            ResetViewStates();
            ShowShoppingCart = true;

            foreach (var item in CartItems)
            {
                item.Cleanup();
            }

            LoadCartItems();
        }

        private void OnCategoryClicked(Category category)
        {
            var cart = _db.ShoppingCart.FirstOrDefault(c => c.IdCustomer == App.CurrentUser.Id);
            var cartProductIds = cart?.CartItem.Select(ci => ci.IdProduct).ToList() ?? new List<int>();

            var products = _db.Product
                .Where(p => p.IdCategory == category.Id)
                .ToList()
                .Select(p => new ProductViewModel(p, _db)
                {
                    IsInCart = cartProductIds.Contains(p.Id),
                    EnableButton = !cartProductIds.Contains(p.Id)
                })
                .ToList();

            Products = new ObservableCollection<ProductViewModel>(products);
            ResetViewStates();
            ShowProducts = true;
        }

        private void OnVKClick()
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "https://vk.com",
                UseShellExecute = true
            });
        }

        private void OnTGClick()
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "https://web.telegram.org",
                UseShellExecute = true
            });
        }

        private void OnBackClicked()
        {
            if (ShowShoppingCart)
            {
                ResetViewStates();
                ShowCategories = true;
            }
            else if (ShowProducts)
            {
                ResetViewStates();
                ShowCategories = true;
                Products.Clear();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
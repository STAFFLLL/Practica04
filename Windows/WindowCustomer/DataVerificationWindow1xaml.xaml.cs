using Practica04.ViewModels;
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

namespace Practica04.Windows.WindowCustomer
{
    /// <summary>
    /// Логика взаимодействия для DataVerificationWindow1xaml.xaml
    /// </summary>
    public partial class DataVerificationWindow1xaml : Window
    {
        public DataVerificationWindow1xaml()
        {
            InitializeComponent();
            DataContext = new VerificationDataViemModel();
        }

    }
}

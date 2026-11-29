using System.Windows;
using Task2.ViewModels;

namespace Task2.Views
{
    /// <summary>
    /// Логика взаимодействия для UserDetailsWindow.xaml
    /// </summary>
    public partial class UserDetailsWindow : Window
    {
        public UserDetailsWindow(UserDetailsViewModel userDetailsViewModel)
        {
            InitializeComponent();
            DataContext = userDetailsViewModel;
        }
    }
}

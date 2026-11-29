using System.Windows;
using Task2.ViewModels;

namespace LabApp.Views
{
    /// <summary>
    /// Логика взаимодействия для AddUserWindow.xaml
    /// </summary>
    public partial class AddUserWindow : Window
    {
        public AddUserWindow(AddUserViewModel addUserViewModel)
        {
            InitializeComponent();
            DataContext = addUserViewModel;
        }
    }
}

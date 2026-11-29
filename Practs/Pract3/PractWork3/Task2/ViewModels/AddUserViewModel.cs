using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PractLibrary.DTOs;
using PractLibrary.Models;
using PractLibrary.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using Views.Task2;

namespace Task2.ViewModels
{
    public partial class AddUserViewModel(UserService userService, RoleService roleService) : ObservableObject
    {

        [ObservableProperty]
        private string _name = "";
        [ObservableProperty]
        private string _surname = "";
        [ObservableProperty]
        private string _login = "";
        [ObservableProperty]
        private string _email = "";
        [ObservableProperty]
        private string _phoneNumber = "";
        [ObservableProperty]
        private string _userRole = "";
        [ObservableProperty]
        private string _password = "";

        [RelayCommand]
        private async Task AddUserAsync()
        {
            var roles = await roleService.GetRoleDtosAsync();

            if (roles is null)
            {
                MessageBox.Show("Список ролей пуст!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var role = roles.FirstOrDefault(u => u.Name == UserRole);

            if (role is null)
            {
                MessageBox.Show("Такой роли не существует!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (String.IsNullOrWhiteSpace(Name)
                || String.IsNullOrWhiteSpace(Surname)
                || String.IsNullOrWhiteSpace(Login)
                || String.IsNullOrWhiteSpace(Email)
                || String.IsNullOrWhiteSpace(PhoneNumber)
                || String.IsNullOrWhiteSpace(Password))
            {
                MessageBox.Show("Не все поля заполнены!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                await userService.AddUserAsync(new CreateUserDto
                {
                    FirstName = Name,
                    LastName = Surname,
                    Login = Login,
                    Email = Email,
                    PhoneNumber = PhoneNumber,
                    Password = Password,
                    RoleId = role.Id,
                });
                MessageBox.Show("Добавление успешно!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                MainViewModel mainViewModel = new(userService, roleService);
                MainWindow mainWindow = new(mainViewModel);
                mainWindow.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Ошибка!", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}

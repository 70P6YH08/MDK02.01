using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PractLibrary.Contexts;
using PractLibrary.DTOs;
using PractLibrary.Models;
using PractLibrary.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Windows;
using Task2.Views;

namespace Task2.ViewModels
{
    public partial class UserDetailsViewModel(UserDto userDto, UserService userService, RoleService roleService) : ObservableObject
    {
        [ObservableProperty]
        private UserDetailsDto _userDetails = new();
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
        private async Task LoadUserDetailsDataAsync()
        {
            var userDetails = await userService.GetUserDetailsDtoAsync(userDto.Id);

            if (userDetails is null)
            {
                MessageBox.Show("Такого пользователя не существует", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            UserDetails = userDetails;
            Name = userDetails.FirstName ?? "";
            Surname = userDetails.LastName ?? "";
            Login = userDetails.Login;
            Email = userDetails.Email;
            PhoneNumber = userDetails.PhoneNumber;
            UserRole = userDetails.UserRole;
            
        }

        [RelayCommand]
        private async Task UpdateUserAsync()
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

            try
            {
                await userService.UpdateUserAsync(
                    UserDetails.Id,
                    new UpdateUserDto
                    {
                        RoleId = role.Id,
                        FirstName = Name,
                        LastName = Surname,
                        Login = Login,
                        Email = Email,
                        PhoneNumber = PhoneNumber,
                    },
                    Password);

                MessageBox.Show("Изменение успешно", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}

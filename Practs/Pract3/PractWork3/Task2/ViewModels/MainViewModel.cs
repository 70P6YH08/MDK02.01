using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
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
    public partial class MainViewModel(UserService userService, RoleService roleService) : ObservableObject
    {
        [ObservableProperty]
        private int _pageSize = 3;

        [ObservableProperty]
        private int _currentPage = 1;

        [ObservableProperty]
        private string _searchField = "";

        [ObservableProperty]
        private UserDto _selectedUser = new();

        [ObservableProperty]
        private ObservableCollection<UserDto> _displayedUsers = new();

        private int _pageCount;
        private List<UserDto> _users = new();

        [RelayCommand]
        private async Task LoadUserDtosAsync()
        {
            var users = await userService.GetUserDtosAsync();

            if (users is null)
            {
                MessageBox.Show("Список пуст!");
                return;
            }

            _users = users;
            _pageCount = (int)Math.Ceiling((double)_users.Count / PageSize);
            SetUsersData();
        }

        [RelayCommand]
        private void SetUsersData()
        {
            var prettyUsers = _users
                .Where(u => u.FirstName.Contains(SearchField)
                    || u.Login.Contains(SearchField)
                    || u.UserRole.Contains(SearchField))
                .Skip((CurrentPage - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            DisplayedUsers = new ObservableCollection<UserDto>(prettyUsers);
        }

        [RelayCommand]
        private void PrevPage()
        {
            if (CurrentPage > 1)
                CurrentPage--;

            SetUsersData();
        }

        [RelayCommand]
        private void NextPage()
        {
            if (CurrentPage < _pageCount)
                CurrentPage++;

            SetUsersData();
        }

        [RelayCommand]
        private async Task DeleteUserAsync()
        {
            var selectedUser = SelectedUser;

            if (selectedUser is null)
            {
                MessageBox.Show("Пользователь не выбран", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                await userService.DeleteUserAsync(selectedUser.Id);
                MessageBox.Show("Пользователь успешно удалён", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                await LoadUserDtosAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        [RelayCommand]
        private async Task ReviewUserAsync()
        {
            var selectedUser = SelectedUser;

            if (selectedUser is null)
            {
                MessageBox.Show("Пользователь не выбран", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            UserDetailsViewModel userDetailsViewModel = new(selectedUser, userService, roleService);

            UserDetailsWindow userDetailsWindow = new(userDetailsViewModel);
            userDetailsWindow.ShowDialog();
        }

        partial void OnSearchFieldChanged(string value)
        {
            SetUsersDataCommand.Execute(value);
        }
    }
}

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PractLibrary.DTOs;
using PractLibrary.Services;
using System.Collections.ObjectModel;

namespace PractLibrary.ViewModels
{
    public partial class MainViewModel(UserService userService) : ObservableObject
    {
        private readonly UserService _userService = userService;

        [ObservableProperty]
        private ObservableCollection<UserDto> _userDtos = new();

        //[RelayCommand]

    }
}

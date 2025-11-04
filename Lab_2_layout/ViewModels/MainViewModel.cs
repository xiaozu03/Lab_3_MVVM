using CommunityToolkit.Mvvm.Input;
using Lab_2_layout.Services; // <-- THIS IS THE FIX

namespace Lab_2_layout.ViewModels
{
    public partial class MainViewModel : BaseViewModel
    {
        private readonly INavigationService _navigationService;

        // The navigation service is "injected" by DI
        public MainViewModel(INavigationService navigationService)
        {
            _navigationService = navigationService;
        }

        // This creates an ICommand called "GoToPetsCommand"
        // that will execute the "GoToPets" method.
        [RelayCommand]
        private async Task GoToPets()
        {
            await _navigationService.GoToPetListingsAsync();
        }
    }
}
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Lab_2_layout.Models;
using Lab_2_layout.Services;

namespace Lab_2_layout.ViewModels
{
    [QueryProperty(nameof(SelectedPet), "SelectedPet")]
    public partial class PetDetailsViewModel : BaseViewModel
    {
        // FIX for CS8618: Made the field nullable with '?'
        private Pet? _selectedPet;

        // Manual property to replace [ObservableProperty]
        public Pet? SelectedPet
        {
            get => _selectedPet;
            set => SetProperty(ref _selectedPet, value);
        }

        private bool _isHeartFilled = false;

        [RelayCommand]
        private async Task Like()
        {
            _isHeartFilled = !_isHeartFilled;

            // FIX for CS0619: Use Shell.Current.DisplayAlert
            if (_isHeartFilled)
            {
                await Shell.Current.DisplayAlert("Like", "You liked this pet!", "OK");
            }
            else
            {
                await Shell.Current.DisplayAlert("Unlike", "You unliked this pet.", "OK");
            }
        }

        [RelayCommand]
        private async Task Adopt()
        {
            if (SelectedPet != null)
            {
                // FIX for CS0619: Use Shell.Current.DisplayAlert
                await Shell.Current.DisplayAlert(
                    "Congratulations!",
                    $"You've successfully started the adoption process for {SelectedPet.Name}!",
                    "Yay!");
            }
            else
            {
                await Shell.Current.DisplayAlert("Error", "Could not retrieve pet details.", "OK");
            }
        }
    }
}
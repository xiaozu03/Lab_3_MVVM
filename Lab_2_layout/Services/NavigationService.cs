using Lab_2_layout.Models;
using Lab_2_layout.Views;
using Lab_2_layout.Services; // <-- This class also needs to 'use' its own namespace

// 1. Make sure the namespace is correct
namespace Lab_2_layout.Services
{
    // 2. Make sure the class is public and implements the interface
    public class NavigationService : INavigationService
    {
        public Task GoToMainPageAsync()
        {
            return Shell.Current.GoToAsync($"//{nameof(MainPage)}");
        }

        public Task GoToPetListingsAsync()
        {
            return Shell.Current.GoToAsync(nameof(PetListingsPage));
        }

        public Task GoToPetDetailsAsync(Pet pet)
        {
            return Shell.Current.GoToAsync(nameof(PetDetailsPage), new Dictionary<string, object>
            {
                { "SelectedPet", pet }
            });
        }
    }
}
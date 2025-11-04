using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Lab_2_layout.Models;
using Lab_2_layout.Services; // <-- FIX 1: Added this line
using System.Collections.ObjectModel;

namespace Lab_2_layout.ViewModels
{
    public partial class PetListingsViewModel : BaseViewModel
    {
        private readonly INavigationService _navigationService;

        // FIX 2: Removed [ObservableProperty] from these fields
        private ObservableCollection<Pet> _pets;
        private Pet? _selectedPet;

        // Public property for Pets
        public ObservableCollection<Pet> Pets
        {
            get => _pets;
            set => SetProperty(ref _pets, value);
        }

        // Public property for SelectedPet
        public Pet? SelectedPet
        {
            get => _selectedPet;
            set
            {
                if (SetProperty(ref _selectedPet, value))
                {
                    // Call our private method when the property changes
                    OnSelectedPetChanged(value);
                }
            }
        }

        public PetListingsViewModel(INavigationService navigationService)
        {
            _navigationService = navigationService;

            // This initialization fixes the nullability warning for _pets
            _pets = new ObservableCollection<Pet>();

            LoadPets();
        }

        // This is now just a private helper method, not a 'partial' one
        private void OnSelectedPetChanged(Pet? value)
        {
            if (value == null)
                return;

            MainThread.BeginInvokeOnMainThread(async () =>
            {
                await _navigationService.GoToPetDetailsAsync(value);
            });
        }

        private void LoadPets()
        {
            Pets = new()
            {
                new() { Id = 1, Name = "Stephen", Breed = "LaBuBu", Age = 1, Gender = "Male", Location = "3B,Lorong 88, Taman Rantau Panjang, 96000 Sibu, Sarawak", OwnerName = "Choo Jungkook", OwnerDate = "1.11.2024", Description = "Hi! Stephen is simply a tiny tornado of fur, wrinkles, and endless charm!", ImageUrl = "stephen.jpg" },
                new() { Id = 2, Name = "Alvin", Breed = "Kuromi", Age = 2, Gender = "Female", Location = "No.1, Jalan University, 96000, Sibu, Sarawak", OwnerName = "Choo TaeHyung", OwnerDate = "1.10.2024", Description = "Alvin is a friendly and energetic doggie looking for a family to love.", ImageUrl = "alvin.jpeg" }
            };
        }
    }
}
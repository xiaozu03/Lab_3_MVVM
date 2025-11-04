using Lab_2_layout.Models;
using Lab_2_layout.ViewModels; // Add this
using System.Collections.ObjectModel;

namespace Lab_2_layout.Views
{
    public partial class PetListingsPage : ContentPage
    {
        public PetListingsPage(PetListingsViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;

            viewModel.PropertyChanged += (sender, e) =>
            {
                if (e.PropertyName == nameof(PetListingsViewModel.SelectedPet) && viewModel.SelectedPet == null)
                {
                    // --- FIX IS HERE ---
                    if (sender is PetListingsViewModel vm)
                    {
                        // We actually want to clear the CollectionView's selection
                        // This logic is a bit complex, let's find the control
                        var collectionView = this.FindByName<CollectionView>("PetCollectionView"); // Give your CollectionView an x:Name
                        if (collectionView != null)
                        {
                            collectionView.SelectedItem = null;
                        }
                    }
                }
            };
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            if (BindingContext is PetListingsViewModel vm && vm.SelectedPet != null)
            {
                vm.SelectedPet = null; // This now works because SelectedPet is nullable
            }
        }
    }
}
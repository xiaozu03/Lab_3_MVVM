using Lab_2_layout.Models;
using Lab_2_layout.ViewModels; // Add this

namespace Lab_2_layout.Views // Update namespace
{
    public partial class PetDetailsPage : ContentPage
    {
        // The constructor no longer takes a Pet object!
        public PetDetailsPage(PetDetailsViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel; // Set the VM as the context
        }

        private async void OnHeartTapped(object sender, TappedEventArgs e)
        {
            // --- THIS IS VIEW LOGIC (Animation) ---
            // It stays in the code-behind
            await HeartFrame.ScaleTo(1.2, 100, Easing.Linear);
            await HeartFrame.ScaleTo(1.0, 100, Easing.Linear);

            // This fixes the "Use pattern matching" warning
            if (HeartImage is Image heartImage)
            {
                // We're just toggling the icon for visual feedback.
                // The "real" logic is in the ViewModel.
                // (Your original code was just toggling the same icon)
                heartImage.Source = "heart_icon.png";
            }

            // --- THIS IS THE CHANGE ---
            // Get the ViewModel from the BindingContext and call its command
            if (BindingContext is PetDetailsViewModel viewModel)
            {
                viewModel.LikeCommand.Execute(null);
            }
        }

        // The OnAdoptionButtonClicked method is GONE!
    }
}
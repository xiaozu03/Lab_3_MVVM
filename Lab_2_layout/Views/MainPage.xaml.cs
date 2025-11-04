using Lab_2_layout.ViewModels;

namespace Lab_2_layout.Views
{
    public partial class MainPage : ContentPage
    {
        // The ViewModel is injected via the constructor
        public MainPage(MainViewModel viewModel)
        {
            InitializeComponent();

            // Set the BindingContext to our ViewModel
            BindingContext = viewModel;
        }

        // The OnFindYourPetButtonClicked method is now GONE!
    }
}
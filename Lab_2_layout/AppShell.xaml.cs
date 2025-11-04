using Lab_2_layout.Views; // Add this

namespace Lab_2_layout
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // --- ADD THIS ---
            // Register our pages for navigation routing
            Routing.RegisterRoute(nameof(PetListingsPage), typeof(PetListingsPage));
            Routing.RegisterRoute(nameof(PetDetailsPage), typeof(PetDetailsPage));
            // --- END ADD ---
        }
    }
}

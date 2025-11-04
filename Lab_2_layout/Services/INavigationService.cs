using Lab_2_layout.Models;

// 1. Make sure the namespace is correct
namespace Lab_2_layout.Services
{
    // 2. Make sure the interface is public
    public interface INavigationService
    {
        Task GoToMainPageAsync();
        Task GoToPetListingsAsync();
        Task GoToPetDetailsAsync(Pet pet);
    }
}

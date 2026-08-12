using MtgCollection.Models;

namespace MtgCollection.Services
{
    public interface IDatabaseService
    {
        Task InitializeAsync();
        Task<List<Box>> GetBoxesAsync();
        Task<Box?> GetBoxAsync(Guid id);
        Task SaveBoxAsync(Box box);
        Task DeleteBoxAsync(Box box);
        Task<List<Card>> GetCardsAsync();
        Task<Card?> GetCardAsync(Guid id);
        Task<Card?> GetCardByScryfallIdAsync(Guid scryfallId);
        Task SaveCardAsync(Card card);
        Task DeleteCardAsync(Card card);

    }
}
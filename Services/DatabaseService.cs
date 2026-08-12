using SQLite;
using MtgCollection.Models;

namespace MtgCollection.Services
{
    public class DatabaseService : IDatabaseService
    {
        private SQLiteAsyncConnection? _database;

        public async Task InitializeAsync()
        {
            string path = Path.Combine(FileSystem.AppDataDirectory, "MtgCollection.db3");

            _database = new SQLiteAsyncConnection(path);

            await _database.CreateTableAsync<Card>();
            await _database.CreateTableAsync<Box>();
            await _database.CreateTableAsync<BoxCard>();
        }

        public async Task<List<Box>> GetBoxesAsync()
        {
            return await GetConnection().Table<Box>().ToListAsync();
        }

        public async Task<Box?> GetBoxAsync(Guid id)
        {
            return await GetConnection().Table<Box>().Where(x => x.Id == id).FirstOrDefaultAsync();
        }

        public async Task SaveBoxAsync(Box box)
        {
            await GetConnection().InsertOrReplaceAsync(box);
        }

        public async Task DeleteBoxAsync(Box box)
        {
            await GetConnection().DeleteAsync(box);
        }

        public async Task<List<Card>> GetCardsAsync()
        {
            return await GetConnection().Table<Card>().ToListAsync();
        }

        public async Task<Card?> GetCardAsync(Guid id)
        {
            return await GetConnection().Table<Card>().Where(x => x.Id == id).FirstOrDefaultAsync();
        }

        public async Task<Card?> GetCardByScryfallIdAsync(Guid scryfallId)
        {
            return await GetConnection().Table<Card>().Where(x => x.ScryfallId == scryfallId).FirstOrDefaultAsync();
        }

        public async Task SaveCardAsync(Card card)
        {
            await GetConnection().InsertOrReplaceAsync(card);
        }

        public async Task DeleteCardAsync(Card card)
        {
            await GetConnection().DeleteAsync(card);
        }
        public async Task<List<BoxCard>> GetBoxCardsByBoxIdAsync(Guid boxId)
        {
            return await GetConnection().Table<BoxCard>().Where(x => x.BoxId == boxId).ToListAsync();
        }
        public async Task<BoxCard?> GetBoxCardAsync(Guid boxId, Guid cardId)
        {
            return await GetConnection().Table<BoxCard>().Where(x => x.BoxId == boxId && x.CardId == cardId).FirstOrDefaultAsync();
        }
        public async Task SaveBoxCardAsync(BoxCard boxCard)
        {
            await GetConnection().InsertOrReplaceAsync(boxCard);
        }
        public async Task DeleteBoxCardAsync(BoxCard boxCard)
        {
            await GetConnection().DeleteAsync(boxCard);
        }

        private SQLiteAsyncConnection GetConnection()
        {
            if (_database == null)
            {
                throw new InvalidOperationException("Datenbank wurde noch nicht initialisiert.");
            }

            return _database;
        }
    }
}
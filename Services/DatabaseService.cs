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
    }
}
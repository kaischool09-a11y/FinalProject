
using SQLite;
using Models;

namespace Data
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection database;

        public DatabaseService()
        {
            string dbPath = Path.Combine(
                FileSystem.AppDataDirectory,
                "MyTV.db3");

            database = new SQLiteAsyncConnection(dbPath);
        }

        public async Task InitializeDatabase()
        {
            await database.CreateTableAsync<User>();
            await database.CreateTableAsync<MediaItem>();
            await database.CreateTableAsync<WatchlistItem>();
            await database.CreateTableAsync<Rating>();
            await database.CreateTableAsync<ViewingHistoryItem>();
        }
        public async Task<int> AddUser(User user)
        {
            return await database.InsertAsync(user);
        }

        public async Task<User> GetUserByUsername(string username)
        {
            return await database.Table<User>()
                .Where(u => u.Username == username)
                .FirstOrDefaultAsync();
        }
        public async Task<int> UpdateUser(User user)
        {
            return await database.UpdateAsync(user);
        }
        public async Task<int> AddMediaItem(MediaItem mediaItem)
        {
            return await database.InsertAsync(mediaItem);
        }

        public async Task<int> AddRating(Rating rating)
        {
            return await database.InsertAsync(rating);
        }

        public async Task<int> AddWatchlistItem(WatchlistItem item)
        {
            return await database.InsertAsync(item);
        }

        public async Task<int> AddViewingHistoryItem(ViewingHistoryItem item)
        {
            return await database.InsertAsync(item);
        }
    }
}

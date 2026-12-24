using SQLite;
using Models;
using MyTV;

namespace Services
{
    public class SQLiteDatabaseService : IDatabaseService
    {
        private SQLiteAsyncConnection? database;
        private readonly string databasePath;
        private readonly SQLiteOpenFlags flags;

        public SQLiteDatabaseService()
        {
            databasePath = Constants.DatabasePath;
            flags = Constants.Flags;
        }

        // אתחול מסד הנתונים
        public async Task InitializeAsync()
        {
            if (database != null)
                return;

            database = new SQLiteAsyncConnection(databasePath, flags);

            await database.CreateTableAsync<User>();
            await database.CreateTableAsync<MediaItem>();
            await database.CreateTableAsync<WatchlistItem>();
            await database.CreateTableAsync<Rating>();
            await database.CreateTableAsync<ViewingHistoryItem>();

            await SeedInitialDataAsync();
        }

        // יצירת נתוני התחלה
        public async Task SeedInitialDataAsync()
        {
            if (database == null)
                return;

            User existingAdmin = await database.Table<User>()
                .Where(u => u.Username == "admin")
                .FirstOrDefaultAsync();

            if (existingAdmin != null)
                return;

            User admin = new User
            {
                Username = "admin",
                Password = "admin123",
                Role = "Admin",
                IsBlocked = false
            };

            await database.InsertAsync(admin);

            MediaItem movie = new MediaItem
            {
                TmdbId = 550,
                Title = "Fight Club",
                Overview = "A man forms an unusual friendship.",
                PosterPath = "",
                MediaType = "Movie",
                ReleaseDate = "1999-10-15",
                Genre = "Drama"
            };

            await database.InsertAsync(movie);

            WatchlistItem watchlistItem = new WatchlistItem
            {
                UserId = admin.UserId,
                MediaItemId = movie.MediaItemId,
                DateAdded = DateTime.Now
            };

            await database.InsertAsync(watchlistItem);

            Rating rating = new Rating
            {
                UserId = admin.UserId,
                MediaItemId = movie.MediaItemId,
                Score = 5,
                Review = "Excellent movie!",
                DateRated = DateTime.Now
            };

            await database.InsertAsync(rating);

            ViewingHistoryItem historyItem = new ViewingHistoryItem
            {
                UserId = admin.UserId,
                MediaItemId = movie.MediaItemId,
                DateWatched = DateTime.Now
            };

            await database.InsertAsync(historyItem);
        }

        // Users
        public async Task<int> RegisterUserAsync(User user)
        {
            await InitializeAsync();
            return await database!.InsertAsync(user);
        }

        public async Task<User> ValidateUserAsync(
            string username, string password)
        {
            await InitializeAsync();

            return await database!.Table<User>()
                .Where(u => u.Username == username &&
                            u.Password == password)
                .FirstOrDefaultAsync();
        }

        public async Task<bool> DoesUserExistAsync(string username)
        {
            await InitializeAsync();

            User user = await database!.Table<User>()
                .Where(u => u.Username == username)
                .FirstOrDefaultAsync();

            return user != null;
        }

        public async Task<User> GetUserAsync(int userId)
        {
            await InitializeAsync();

            return await database!.Table<User>()
                .Where(u => u.UserId == userId)
                .FirstOrDefaultAsync();
        }

        // MediaItems
        public async Task<int> AddMediaItemAsync(MediaItem item)
        {
            await InitializeAsync();
            return await database!.InsertAsync(item);
        }

        public async Task<List<MediaItem>> GetMediaItemsAsync()
        {
            await InitializeAsync();
            return await database!.Table<MediaItem>().ToListAsync();
        }

        public async Task<int> UpdateMediaItemAsync(MediaItem item)
        {
            await InitializeAsync();
            return await database!.UpdateAsync(item);
        }

        public async Task<int> DeleteMediaItemAsync(int itemId)
        {
            await InitializeAsync();
            return await database!.DeleteAsync<MediaItem>(itemId);
        }

        // WatchlistItems
        public async Task<int> AddWatchlistItemAsync(WatchlistItem item)
        {
            await InitializeAsync();
            return await database!.InsertAsync(item);
        }

        public async Task<List<WatchlistItem>> GetWatchlistItemsAsync(int userId)
        {
            await InitializeAsync();

            return await database!.Table<WatchlistItem>()
                .Where(w => w.UserId == userId)
                .ToListAsync();
        }

        public async Task<int> UpdateWatchlistItemAsync(WatchlistItem item)
        {
            await InitializeAsync();
            return await database!.UpdateAsync(item);
        }

        public async Task<int> DeleteWatchlistItemAsync(int itemId)
        {
            await InitializeAsync();
            return await database!.DeleteAsync<WatchlistItem>(itemId);
        }

        // Ratings
        public async Task<int> AddRatingAsync(Rating rating)
        {
            await InitializeAsync();
            return await database!.InsertAsync(rating);
        }

        public async Task<List<Rating>> GetRatingsAsync(int userId)
        {
            await InitializeAsync();

            return await database!.Table<Rating>()
                .Where(r => r.UserId == userId)
                .ToListAsync();
        }

        public async Task<int> UpdateRatingAsync(Rating rating)
        {
            await InitializeAsync();
            return await database!.UpdateAsync(rating);
        }

        public async Task<int> DeleteRatingAsync(int ratingId)
        {
            await InitializeAsync();
            return await database!.DeleteAsync<Rating>(ratingId);
        }

        // ViewingHistory
        public async Task<int> AddViewingHistoryItemAsync(ViewingHistoryItem item)
        {
            await InitializeAsync();
            return await database!.InsertAsync(item);
        }

        public async Task<List<ViewingHistoryItem>> GetViewingHistoryAsync(int userId)
        {
            await InitializeAsync();

            return await database!.Table<ViewingHistoryItem>()
                .Where(v => v.UserId == userId)
                .ToListAsync();
        }

        public async Task<int> UpdateViewingHistoryItemAsync(ViewingHistoryItem item)
        {
            await InitializeAsync();
            return await database!.UpdateAsync(item);
        }

        public async Task<int> DeleteViewingHistoryItemAsync(int itemId)
        {
            await InitializeAsync();
            return await database!.DeleteAsync<ViewingHistoryItem>(itemId);
        }
    }
}
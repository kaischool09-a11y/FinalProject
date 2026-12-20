
using Models;

namespace Services
{
    public interface IDatabaseService
    {
        Task InitializeAsync();

        // Users
        Task<int> RegisterUserAsync(User user);
        Task<User> ValidateUserAsync(string username, string password);
        Task<bool> DoesUserExistAsync(string username);
        Task<User> GetUserAsync(int userId);

        // MediaItems
        Task<int> AddMediaItemAsync(MediaItem item);
        Task<List<MediaItem>> GetMediaItemsAsync();
        Task<int> UpdateMediaItemAsync(MediaItem item);
        Task<int> DeleteMediaItemAsync(int itemId);

        // WatchlistItems
        Task<int> AddWatchlistItemAsync(WatchlistItem item);
        Task<List<WatchlistItem>> GetWatchlistItemsAsync(int userId);
        Task<int> UpdateWatchlistItemAsync(WatchlistItem item);
        Task<int> DeleteWatchlistItemAsync(int itemId);

        // Ratings
        Task<int> AddRatingAsync(Rating rating);
        Task<List<Rating>> GetRatingsAsync(int userId);
        Task<int> UpdateRatingAsync(Rating rating);
        Task<int> DeleteRatingAsync(int ratingId);

        // ViewingHistory
        Task<int> AddViewingHistoryItemAsync(ViewingHistoryItem item);
        Task<List<ViewingHistoryItem>> GetViewingHistoryAsync(int userId);
        Task<int> UpdateViewingHistoryItemAsync(ViewingHistoryItem item);
        Task<int> DeleteViewingHistoryItemAsync(int itemId);
    }
}

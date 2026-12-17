
using SQLite;

namespace Models
{
    [Table("Users")]
    public class User
    {
        [PrimaryKey, AutoIncrement]
        public int UserId { get; set; }

        [Unique, NotNull]
        public string Username { get; set; } = string.Empty;

        [NotNull]
        public string Password { get; set; } = string.Empty;

        [NotNull]
        public string Role { get; set; } = "Registered";

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public bool IsBlocked { get; set; }

        public Rating Rating
        {
            get => default;
            set
            {
            }
        }

        public WatchlistItem WatchlistItem
        {
            get => default;
            set
            {
            }
        }

        public ViewingHistoryItem ViewingHistoryItem
        {
            get => default;
            set
            {
            }
        }
    }
}

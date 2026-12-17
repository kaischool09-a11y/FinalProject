
using SQLite;

namespace Models
{
    [Table("WatchlistItems")]
    public class WatchlistItem
    {
        [PrimaryKey, AutoIncrement]
        public int WatchlistItemId { get; set; }

        [Indexed, NotNull]
        public int UserId { get; set; }

        [Indexed, NotNull]
        public int MediaItemId { get; set; }

        public DateTime DateAdded { get; set; }
    }
}

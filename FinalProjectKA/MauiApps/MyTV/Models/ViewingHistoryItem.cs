
using SQLite;

namespace Models
{
    [Table("ViewingHistory")]
    public class ViewingHistoryItem
    {
        [PrimaryKey, AutoIncrement]
        public int ViewingHistoryItemId { get; set; }

        [Indexed, NotNull]
        public int UserId { get; set; }

        [Indexed, NotNull]
        public int MediaItemId { get; set; }

        public DateTime DateWatched { get; set; }
    }
}

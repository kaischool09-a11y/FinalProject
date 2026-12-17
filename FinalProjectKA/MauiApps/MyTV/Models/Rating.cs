
using SQLite;

namespace Models
{
    [Table("Ratings")]
    public class Rating
    {
        [PrimaryKey, AutoIncrement]
        public int RatingId { get; set; }

        [Indexed, NotNull]
        public int UserId { get; set; }

        [Indexed, NotNull]
        public int MediaItemId { get; set; }

        [NotNull]
        public int Score { get; set; }

        public string Review { get; set; } = string.Empty;

        public DateTime DateRated { get; set; }
    }
}

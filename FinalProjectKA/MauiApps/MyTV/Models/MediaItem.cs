
using SQLite;

namespace Models
{
    [Table("MediaItems")]
    public class MediaItem
    {
        [PrimaryKey, AutoIncrement]
        public int MediaItemId { get; set; }

        [Indexed]
        public int TmdbId { get; set; }

        [NotNull]
        public string Title { get; set; } = string.Empty;

        public string Overview { get; set; } = string.Empty;

        public string PosterPath { get; set; } = string.Empty;

        [NotNull]
        public string MediaType { get; set; } = string.Empty;

        public string ReleaseDate { get; set; } = string.Empty;

        public string Genre { get; set; } = string.Empty;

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

using System;

namespace BIRL.Models
{
    public partial class BooksGenreLink
    {
        public int BookId { get; set; }
        public string GenreId { get; set; }
        public string OwnerId { get; set; }
        public DateTime? Moddate { get; set; }

        public virtual Books Books { get; set; }
        public virtual Genres Genres { get; set; }
    }
}

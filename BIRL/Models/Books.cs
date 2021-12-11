using System;
using System.Collections.Generic;

namespace BIRL.Models
{
    public partial class Books
    {
        public Books()
        {
            BooksAuthorsLink = new HashSet<BooksAuthorsLink>();
            BooksGenreLink = new HashSet<BooksGenreLink>();
            BooksListsLink = new HashSet<BooksListsLink>();
        }

        public int BookId { get; set; }
        public string Title { get; set; }
        public string Edition { get; set; }
        public string FirstPublished { get; set; }
        public string Published { get; set; }
        public string Hardcover { get; set; }
        public string Paperback { get; set; }
        public string Kindle { get; set; }
        public string Nook { get; set; }
        public DateTime? Acquired { get; set; }
        public DateTime? Read { get; set; }
        public string Isbn { get; set; }
        public string Comments { get; set; }
        public string Description { get; set; }
        public string ThumbnailUrl { get; set; }
        public string PreviewUrl { get; set; }
        public string OwnerId { get; set; }
        public DateTime? Moddate { get; set; }

        public virtual ICollection<BooksAuthorsLink> BooksAuthorsLink { get; set; }
        public virtual ICollection<BooksGenreLink> BooksGenreLink { get; set; }
        public virtual ICollection<BooksListsLink> BooksListsLink { get; set; }
    }
}

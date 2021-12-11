using System;

namespace BIRL.Models
{
    public partial class BooksAuthorsLink
    {
        public int BookId { get; set; }
        public int AuthorId { get; set; }
        public string OwnerId { get; set; }
        public DateTime? Moddate { get; set; }

        public virtual Authors Authors { get; set; }
        public virtual Books Books { get; set; }
    }
}

using System;
using System.Collections.Generic;

namespace BIRL.Models
{
    public partial class Authors
    {
        public Authors()
        {
            BooksAuthorsLink = new HashSet<BooksAuthorsLink>();
        }

        public int AuthorId { get; set; }
        public string Author { get; set; }
        public string Born { get; set; }
        public string Died { get; set; }
        public string Description { get; set; }
        public string OwnerId { get; set; }
        public DateTime? Moddate { get; set; }

        public virtual ICollection<BooksAuthorsLink> BooksAuthorsLink { get; set; }
    }
}

using System;
using System.Collections.Generic;

namespace BIRL.Models
{
    public partial class Lists
    {
        public Lists()
        {
            BooksListsLink = new HashSet<BooksListsLink>();
        }

        public string Name { get; set; }
        public string Description { get; set; }
        public string ListUrl { get; set; }
        public string OwnerId { get; set; }
        public DateTime? Moddate { get; set; }

        public virtual ICollection<BooksListsLink> BooksListsLink { get; set; }
    }
}

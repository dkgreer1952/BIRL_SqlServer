using System;

namespace BIRL.Models
{
    public partial class BooksListsLink
    {
        public int BookId { get; set; }
        public string ListId { get; set; }
        public int? Rank { get; set; }
        public string OwnerId { get; set; }
        public DateTime? Moddate { get; set; }

        public virtual Books Books { get; set; }
        public virtual Lists Lists { get; set; }
    }
}

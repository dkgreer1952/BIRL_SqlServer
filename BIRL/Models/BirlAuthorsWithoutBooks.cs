using System;

namespace BIRL.Models
{
    public partial class BirlAuthorsWithoutBooks
    {
        public int AuthorId { get; set; }
        public string Author { get; set; }
        public DateTime Moddate { get; set; }

        public string OwnerId { get; set; }
    }
}

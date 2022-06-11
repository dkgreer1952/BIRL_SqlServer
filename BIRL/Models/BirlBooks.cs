using System.ComponentModel.DataAnnotations;

namespace BIRL.Models
{
    public partial class BirlBooks
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string AuthorName { get; set; }
        public string Edition { get; set; }
        public string FirstPublished { get; set; }
        public string Published { get; set; }
        public string Hardcover { get; set; }
        public string Paperback { get; set; }
        public string Kindle { get; set; }
        public string Nook { get; set; }

        [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}")]
        public DateTime? Acquired { get; set; }

        [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}")]
        public DateTime? Read { get; set; }
        public string Isbn { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? ModDate { get; set; }
        public string OwnerId { get; set; }
        public int? NumLists { get; set; }
    }
}

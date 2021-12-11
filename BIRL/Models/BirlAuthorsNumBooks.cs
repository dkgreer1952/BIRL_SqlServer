namespace BIRL.Models
{
    public partial class BirlAuthorsNumBooks
    {
        public int AuthorId { get; set; }
        public string Author { get; set; }
        public int? NumBooks { get; set; }
        public int? Have { get; set; }
        public int? Read { get; set; }
        public string OwnerId { get; set; }
    }
}

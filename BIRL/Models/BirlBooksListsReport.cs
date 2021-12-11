namespace BIRL.Models
{
    public partial class BirlBooksListsReport
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string FirstPublished { get; set; }
        public int? NumLists { get; set; }
        public string Have { get; set; }
        public string Read { get; set; }
        public string OwnerId { get; set; }
    }
}

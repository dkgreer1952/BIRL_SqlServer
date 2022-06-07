
namespace BIRL.Models
{
    public partial class BirlBooksByAuthor
    {
        public int AuthorId { get; set; }
        public string AuthorName { get; set; }
        public int? NumBooks { get; set; }
        public int? NumAcquired { get; set; }
        public int? NumRead { get; set; }
        public string OwnerId { get; set; }
    }
}

namespace BIRL.Models;

public partial class BirlDuplicateTitle
{
    public int BookId { get; set; }
    public string Title { get; set; }
    public string AuthorName { get; set; }
    public string Edition { get; set; }
    public string FirstPublished { get; set; }
    public DateTime? Acquired { get; set; }
    public string Isbn { get; set; }
    public string OwnerId { get; set; }
}

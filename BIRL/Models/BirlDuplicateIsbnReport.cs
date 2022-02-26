namespace BIRL.Models;

public partial class BirlDuplicateIsbnReport
{
    public int BookId { get; set; }
    public string Title { get; set; }
    public string AuthorName { get; set; }
    public string Isbn { get; set; }
    public string OwnerId { get; set; }
}

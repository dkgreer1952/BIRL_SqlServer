namespace BIRL.Models;

public partial class BirlAuthorsWithoutBook
{
    public int AuthorId { get; set; }
    public string AuthorName { get; set; }
    public DateTime? Moddate { get; set; }
    public string OwnerId { get; set; }
}

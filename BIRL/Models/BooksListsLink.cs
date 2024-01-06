namespace BIRL.Models;

public partial class BooksListsLink
{
    public int BookId { get; set; }

    public int ListId { get; set; }

    public int? Rank { get; set; }

    public string OwnerId { get; set; }

    public DateTime CreateDate { get; set; }

    public DateTime Moddate { get; set; }

    public virtual Book Book { get; set; }
    public virtual List List { get; set; }
}

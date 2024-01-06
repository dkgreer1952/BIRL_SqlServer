namespace BIRL.Models;

public partial class BooksAuthorsLink
{
    public int BookId { get; set; }

    public int AuthorId { get; set; }

    public string OwnerId { get; set; }

    public DateTime CreateDate { get; set; }

    public virtual Author Author { get; set; }
    public virtual Book Book { get; set; }

}

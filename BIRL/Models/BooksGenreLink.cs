namespace BIRL.Models;

public partial class BooksGenreLink
{
    public int BookId { get; set; }

    public int GenreId { get; set; }

    public string OwnerId { get; set; }

    public DateTime CreateDate { get; set; }

    public virtual Book Book { get; set; }
    public virtual Genre Genre { get; set; }
}

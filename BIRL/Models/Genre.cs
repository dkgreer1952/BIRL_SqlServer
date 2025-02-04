using System.ComponentModel.DataAnnotations;

namespace BIRL.Models;

public partial class Genre
{
    public Genre()
    {
        BooksGenreLinks = new HashSet<BooksGenreLink>();
    }

    public int GenreId { get; set; }

    [Required]
    [MaxLength(35)]
    [RegularExpression(@"^[a-zA-Z]['\-/&\s\d\w]+$", ErrorMessage = "Genre name must begin with a letter, followed by alphanumeric characters or ', -, /, &, or space")]
    [Display(Name = "Name")]
    public string GenreName { get; set; }
    public string OwnerId { get; set; }
    public DateTime CreateDate { get; set; }
    public DateTime Moddate { get; set; }

    public virtual ICollection<BooksGenreLink> BooksGenreLinks { get; set; } = new List<BooksGenreLink>();
}

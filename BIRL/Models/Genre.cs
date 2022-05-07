using System.Collections.Generic;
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
    [MaxLength(25)]
    [Display(Name = "Name")]
    public string GenreName { get; set; }
    public string OwnerId { get; set; }
    public DateTime? CreateDate { get; set; }
    public DateTime? Moddate { get; set; }

    public virtual ICollection<BooksGenreLink> BooksGenreLinks { get; set; }
}

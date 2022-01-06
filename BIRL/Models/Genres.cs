using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BIRL.Models;

public partial class Genres
{
    public Genres()
    {
        BooksGenreLink = new HashSet<BooksGenreLink>();
    }

    [Required]
    public string Genre { get; set; }
    public string OwnerId { get; set; }
    public DateTime? Moddate { get; set; }

    public virtual ICollection<BooksGenreLink> BooksGenreLink { get; set; }
}

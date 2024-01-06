using System;
using System.Collections.Generic;

namespace BIRL.Models;

public partial class Genres
{
    public int GenreId { get; set; }

    public string GenreName { get; set; }

    public string OwnerId { get; set; }

    public DateTime CreateDate { get; set; }

    public DateTime Moddate { get; set; }

    public virtual ICollection<BooksGenreLink> BooksGenreLink { get; set; } = new List<BooksGenreLink>();
}

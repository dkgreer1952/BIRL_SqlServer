using BIRL_Lib;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BIRL.Models;

public partial class Book
{
    public Book()
    {
        BooksAuthorsLinks = new HashSet<BooksAuthorsLink>();
        BooksGenreLinks = new HashSet<BooksGenreLink>();
        BooksListsLinks = new HashSet<BooksListsLink>();
    }

    public int BookId { get; set; }

    [Required]
    [MaxLength(255)]
    public string Title { get; set; }

    [MaxLength(20)]
    public string Edition { get; set; }

    [MaxLength(20)]
    [Display(Name = "First Published")]
    public string FirstPublished { get; set; }

    [MaxLength(20)]
    public string Published { get; set; }
    public string Hardcover { get; set; }
    public string Paperback { get; set; }
    public string Kindle { get; set; }
    public string Nook { get; set; }

    [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy hh:mm tt}", ApplyFormatInEditMode = true)]
    public DateTime? Acquired { get; set; }

    [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy hh:mm tt}", ApplyFormatInEditMode = true)]
    public DateTime? Read { get; set; }

    [MaxLength(30)]
    [Display(Name = "ISBN")]
    [ISBNValidator]
    public string Isbn { get; set; }

    [MaxLength(1000)]
    public string Comments { get; set; }
    public string Description { get; set; }
    public string ThumbnailUrl { get; set; }
    public string PreviewUrl { get; set; }
    public string OwnerId { get; set; }
    public DateTime? CreateDate { get; set; }
    public DateTime? ModDate { get; set; }

    public virtual ICollection<BooksAuthorsLink> BooksAuthorsLinks { get; set; }
    public virtual ICollection<BooksGenreLink> BooksGenreLinks { get; set; }
    public virtual ICollection<BooksListsLink> BooksListsLinks { get; set; }
}

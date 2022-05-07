using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BIRL.Models;

public partial class Author
{
    public Author()
    {
        BooksAuthorsLinks = new HashSet<BooksAuthorsLink>();
    }

    public int AuthorId { get; set; }

    [Required]
    [MaxLength(255)]
    [Display(Name = "Name")]
    public string AuthorName { get; set; }
    
    [MaxLength(25)]
    public string Born { get; set; }
    
    [MaxLength(25)]
    public string Died { get; set; }
    public string Description { get; set; }
    public string OwnerId { get; set; }
    public DateTime? CreateDate { get; set; }
    public DateTime? Moddate { get; set; }

    public virtual ICollection<BooksAuthorsLink> BooksAuthorsLinks { get; set; }
}

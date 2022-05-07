using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BIRL.Models;

public partial class List
{
    public List()
    {
        BooksListsLinks = new HashSet<BooksListsLink>();
    }

    public int ListId { get; set; }

    [Required]
    [MaxLength(10)]
    [RegularExpression(@"^[a-zA-Z][0-9a-zA-Z]+$", ErrorMessage = "List name must begin with a letter, followed by alphanumeric characters")]
    [Display(Name = "Name")]
    public string ListName { get; set; }

    [MaxLength(255)]
    public string Description { get; set; }

    [Display(Name = "URL")]
    [MaxLength(255)]
    public string ListUrl { get; set; }
    public string OwnerId { get; set; }
    public DateTime? CreateDate { get; set; }
    public DateTime? Moddate { get; set; }

    public virtual ICollection<BooksListsLink> BooksListsLinks { get; set; }
}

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
    [RegularExpression(@"^[a-zA-Z]['\-/&\s\d\w]+$", ErrorMessage = "List name must begin with a letter, followed by followed by alphanumeric characters or ', -, /, &, or space")]
    [Display(Name = "Name")]
    public string ListName { get; set; }

    [MaxLength(255)]
    public string Description { get; set; }

    [Display(Name = "URL")]
    [MaxLength(255)]
    public string ListUrl { get; set; }
    public string OwnerId { get; set; }
    public DateTime CreateDate { get; set; }
    public DateTime Moddate { get; set; }

    [Display(Name = "Completed")]
    [MaxLength(25)]
    public string Status { get; set; }

    public virtual ICollection<BooksListsLink> BooksListsLinks { get; set; } = new List<BooksListsLink>();
}

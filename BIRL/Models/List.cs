using System.ComponentModel.DataAnnotations;

namespace BIRL.Models;

public partial class List
{
    [Display(Name = "Id")]
    public int ListId { get; set; }

    [Required]
    [MaxLength(10)]
    [RegularExpression(@"^[a-zA-Z]['\-/&\s\d\w]+$", ErrorMessage = "List name must begin with a letter, followed by followed by alphanumeric characters or ', -, /, &, or space")]
    [Display(Name = "Name")]
    public string ListName { get; set; }

    [MaxLength(255)]
    public string Description { get; set; }

    [Display(Name = "Url")]
    [Url, MaxLength(255)]
    public string ListUrl { get; set; }
    public string OwnerId { get; set; }
    public DateTime CreateDate { get; set; }
    public DateTime Moddate { get; set; }

    [MaxLength(25), Display(Name = "Completed")]
    public string Status { get; set; }

    [Timestamp]
    public byte[] ChangeCheck { get; set; }
    public int? Importance { get; set; }

    [MaxLength(2048)]
    public string Comments { get; set; }
    public string YearRanks { get; set; }

    public virtual ICollection<BooksListsLink> BooksListsLinks { get; set; }
    public virtual ICollection<ListsQty> ListsQtys { get; set; }
}

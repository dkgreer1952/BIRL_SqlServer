using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BIRL.Models;

public partial class Author
{
    [Display(Name = "Id")]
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
    public DateTime CreateDate { get; set; }
    public DateTime Moddate { get; set; }

    [Display(Name = "AKA")]
    public string Aka { get; set; }
    public string Role { get; set; }

    [Timestamp]
    public byte[] ChangeCheck { get; set; }

    [NotMapped]
    public string AuthorAndRole
    {
        get
        {
            return string.IsNullOrEmpty(Role) ? AuthorName : $"{AuthorName} ({Role})";
        }
    }
    public virtual ICollection<BooksAuthorsLink> BooksAuthorsLinks { get; set; }
}

using System.ComponentModel.DataAnnotations;

namespace BIRL.Models;

public partial class Filters
{
    public int FilterId { get; set; }

    public int GroupId { get; set; }

    [Display(Name = "Order")]
    [Range(1, int.MaxValue)]
    public int SortOrder { get; set; }

    [Required]
    [MaxLength(50)]
    public string Description { get; set; }

    [Required]
    [MaxLength(2048)]
    public string Query { get; set; }

    public string OwnerId { get; set; }

    public DateTime CreateDate { get; set; }

    public DateTime ModDate { get; set; }

    public virtual FilterGroups FilterGroups { get; set; }
}

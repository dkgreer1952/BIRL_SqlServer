using System.ComponentModel.DataAnnotations;

namespace BIRL.Models;

public partial class FilterGroups
{
    public int GroupId { get; set; }

    [Display(Name = "Order")]
    [Range(1, int.MaxValue)]
    public int SortOrder { get; set; }

    [Required]
    [MaxLength(50)]
    [Display(Name = "Group Name")]
    public string GroupName { get; set; }

    public string OwnerId { get; set; }

    public DateTime CreateDate { get; set; }

    public DateTime ModDate { get; set; }

    public virtual ICollection<Filters> Filters { get; } = new List<Filters>();
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BIRL.Models;

public partial class FilterGroups
{
    public int GroupId { get; set; }

    public int SortOrder { get; set; }

    [Required]
    [MaxLength(50)]
    public string GroupName { get; set; }

    public string OwnerId { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateTime? ModDate { get; set; }

    public virtual ICollection<Filters> Filters { get; } = new List<Filters>();
}

using System;
using System.Collections.Generic;

namespace BIRL.Models;

public partial class Filters
{
    public int FilterId { get; set; }

    public int GroupId { get; set; }

    public int SortOrder { get; set; }

    public string Description { get; set; }

    public string Query { get; set; }

    public string OwnerId { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateTime? ModDate { get; set; }

    public virtual FilterGroups FilterGroups { get; set; }
}

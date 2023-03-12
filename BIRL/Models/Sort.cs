using System;
using System.Collections.Generic;

namespace BIRL.Models;

public partial class Sort
{
    public string SortCol { get; set; }

    public string SortDir { get; set; }

    public string OrderBy { get; set; }

    public string OwnerId { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateTime? ModDate { get; set; }
}

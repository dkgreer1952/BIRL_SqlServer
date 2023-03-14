using System;
using System.Collections.Generic;

namespace BIRL.Models;

public partial class Sort
{
    public string SortCol { get; set; }

    public string AscOrder { get; set; }

    public string DescOrder { get; set; }

    public int? ColOrder { get; set; }

    public string OwnerId { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateTime? ModDate { get; set; }
}

using System;
using System.Collections.Generic;

namespace BIRL.Models;

public partial class BirlBooksByListAndRank
{
    public int ListId { get; set; }

    public int NumBooks { get; set; }

    public int? Rank { get; set; }

    public string OwnerId { get; set; }

    public string ListName { get; set; }

    public string Description { get; set; }

    public string YearRanks { get; set; }

    public int? Qty { get; set; }
}

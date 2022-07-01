using System;
using System.Collections.Generic;

namespace BIRL.Models
{
    public partial class BirlAcquiredByYearPhysical
    {
        public int? Year { get; set; }
        public string OwnerId { get; set; }
        public int? NumBooks { get; set; }
    }
}

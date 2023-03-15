using System;
using System.Collections.Generic;

namespace BIRL.Models;

public partial class Options
{
    public string ConfigCategory { get; set; }

    public string ConfigKey { get; set; }

    public string ConfigValue { get; set; }

    public string OwnerId { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateTime? ModDate { get; set; }
}

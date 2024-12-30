using System;
using System.Collections.Generic;

namespace BIRL.Models;

public partial class Logs
{
    public int LogId { get; set; }

    public string Category { get; set; }

    public string LogLevel { get; set; }

    public int? EventId { get; set; }

    public string Message { get; set; }

    public string Source { get; set; }

    public string Stacktrace { get; set; }

    public DateTime LogDate { get; set; }
}

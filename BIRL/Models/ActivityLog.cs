using System.ComponentModel.DataAnnotations;

namespace BIRL.Models;

public partial class ActivityLog
{
    public int Id { get; set; }
    public string Type { get; set; }

    [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
    public DateTime? LogDate { get; set; }
    public string Entry { get; set; }
}

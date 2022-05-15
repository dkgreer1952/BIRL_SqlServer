using System.ComponentModel.DataAnnotations;

namespace BIRL.Models;

public partial class ActivityLog
{
    public int Id { get; set; }

    [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
    public DateTime? LogDate { get; set; }
    public string Entry { get; set; }
    public string Status { get; set; }

    [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
    public DateTime? Moddate { get; set; }

}

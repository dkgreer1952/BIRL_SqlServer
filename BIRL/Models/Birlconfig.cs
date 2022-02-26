namespace BIRL.Models;

public partial class Birlconfig
{
    public string Configcategory { get; set; }
    public string ConfigKey { get; set; }
    public string ConfigValue { get; set; }
    public string OwnerId { get; set; }
    public string Sortdir { get; set; }
    public DateTime? CreateDate { get; set; }
    public DateTime? Moddate { get; set; }
}

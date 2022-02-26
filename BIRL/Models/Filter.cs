namespace BIRL.Models;

public partial class Filter
{
    public int FilterId { get; set; }
    public string Description { get; set; }
    public string Query { get; set; }
    public string OwnerId { get; set; }
    public DateTime? CreateDate { get; set; }
    public DateTime? Moddate { get; set; }
}

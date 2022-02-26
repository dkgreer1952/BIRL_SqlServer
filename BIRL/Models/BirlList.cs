namespace BIRL.Models;

public partial class BirlList
{

    public int ListId { get; set; }
    public string ListName { get; set; }
    public string Description { get; set; }
    public string ListUrl { get; set; }
    public string OwnerId { get; set; }
    public int? NumBooks { get; set; }
}

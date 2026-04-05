namespace BIRL.Models;

public partial class GenreBooks
{
    public GenreBooks() { }
    public int BookId { get; set; }
    public int GenreID { get; set; }
    public string GenreName { get; set; }
    public string Owner { get; set; }

}
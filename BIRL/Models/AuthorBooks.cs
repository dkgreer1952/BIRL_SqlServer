namespace BIRL.Models;

public partial class AuthorBooks
{
    public AuthorBooks() { }
    public int BookId { get; set; }
    public int AuthorID { get; set; }
    public string AuthorName { get; set; }
    public string Role { get; set; }
    public string AuthorAndRole
    {
        get
        {
            return string.IsNullOrEmpty(Role) ? AuthorName : $"{AuthorName} ({Role})";
        }
    }
    public string Owner { get; set; }
}

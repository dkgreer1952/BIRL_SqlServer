using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace BIRL.Pages.Books;

public class Booklist
{
    public Booklist() { }

    public Booklist(List inList, int? inRank, DateTime? createDate, bool bAdded)
    {
        Listid = inList.ListId;
        ListName = inList.ListName;
        Description = inList.Description;
        Rank = inRank;
        Ownerid = inList.OwnerId;
        Added = bAdded;
        CreateDate = createDate;
    }
    public int Listid { get; set; }
    public string ListName { get; set; }
    public string Description { get; set; }
    public int? Rank { get; set; }
    public string Ownerid { get; set; }
    public bool Added { get; set; }
    public DateTime? CreateDate { get; set; }
}

public class BookCoverModel
{
    public string imageUrl { get; set; }
    public string bookLink { get; set; }
    public string bookCoverBase64 { get; set; }
    public long? Size { get; set; }
}

//Manually synchronize AuthorRecord with AuthorRecord interface in globals.ts
public record AuthorRecord(int Id, string Name, string AKA, string Role, string Born, string Died, string NameAndRole);

//Manually synchronize Author class in globals.ts with this class
public class Authors
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Role { get; set; }
    public string OwnerId { get; set; }
    public string NameAndRole
    {
        get
        {
            return Role.IsEmpty() ? Name : $"{Name} ({Role})";
        }
    }
    public Authors() { }
    public Authors(Author theAuthor)
    {
        Id = theAuthor.AuthorId;
        Name = theAuthor.AuthorName;
        Role = theAuthor.Role;
        OwnerId = theAuthor.OwnerId;
    }
}

public partial class BaseBooksPageModel : BasePageModel
{
    public BaseBooksPageModel(BIRLContext context,
        IConfiguration configuration,
        IAuthorizationService authorizationService,
        ILogger logger,
        IOptionsValues options)
        : base(context, configuration, authorizationService, options, logger)
    {
    }

    public class DateValidator : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (!string.IsNullOrEmpty(value?.ToString()))
            {
                if (DateTime.TryParse(value.ToString(), out DateTime theDate))
                {
                    if (theDate > DateTime.Now)
                    {
                        return new ValidationResult("No future date");
                    }
                }
                else
                {
                    return new ValidationResult("Invalid date");
                }
            }

            return ValidationResult.Success;
        }
    }

    #region Properties
    [BindProperty]
    public string ChangeCheckStr { get; set; }

    [BindProperty]
    public string msgInfo { get; set; }

    [BindProperty(SupportsGet = true)]
    public Book Book { get; set; }

    [BindProperty]
    public bool chkHardcover { get; set; }
    [BindProperty]
    public bool chkPaperback { get; set; }
    [BindProperty]
    public bool chkKindle { get; set; }
    [BindProperty]
    public bool chkNook { get; set; }
    [BindProperty, Display(Name = "Do not update Moddate")]
    public bool NoUpdateModDate { get; set; }

    public int SelectedAuthorId { get; set; }
    public int SelectedListId { get; set; }
    public int SelectedGenreId { get; set; }

    public List<Authors> AssignedAuthors { get; set; }
    public List<Genre> AssignedGenres { get; set; }
    public List<Booklist> AssignedLists { get; set; }

    [BindProperty]
    public List<string> NewAuthors { get; set; }

    [BindProperty]
    [DateValidator]
    [Display(Name = "Acquired")]
    public string AcquiredStr { get; set; }

    [BindProperty]
    [DateValidator]
    [Display(Name = "Read")]
    public string ReadStr { get; set; }

    [BindProperty]
    public int? SelectedVolume { get; set; } = null;

    [BindProperty]
    public string jsonAssignedAuthors { get; set; }

    [BindProperty]
    public string jsonAssignedLists { get; set; }

    [BindProperty]
    public string jsonAssignedGenres { get; set; }

    [BindProperty]
    public BookCoverModel BookCover { get; set; } = new();

    #endregion

    #region Methods

    protected void RebuildAssignments()
    {
        //The serialization of the content in these json* properties was done by the Response.Ok functions in the
        //Minimal API functions in Program.cs.  Response.Ok produces different case for property names
        //than JsonSerializer.Deserialize normally expects, thus set the deserialization to be case-insensitive here.

        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);

        AssignedAuthors = jsonAssignedAuthors.IsEmpty() ? [] : JsonSerializer.Deserialize<List<Authors>>(jsonAssignedAuthors, options);

        AssignedLists = jsonAssignedLists.IsEmpty() ? [] : JsonSerializer.Deserialize<List<Booklist>>(jsonAssignedLists, options);

        AssignedGenres = jsonAssignedGenres.IsEmpty() ? [] : JsonSerializer.Deserialize<List<Genre>>(jsonAssignedGenres, options);

    }

    #endregion

    //Handlers for UI element interactions
    #region Handlers

    //In the View handlers below, the choice to use POST requests over GET is driven by the potentially large inbound json data,
    //particularly in the case of AssignedListsPartial.  POST has no limits on request data, whereas GET does.
    //Thus for consistency, all these handlers use POST.

    #region Authors
    public PartialViewResult OnPostAssignedAuthorsPartial([FromBody] List<Authors> authors)
    {
        return Partial("_AssignedAuthorsPartial", authors);
    }

    #endregion

    #region Lists
    public PartialViewResult OnPostAssignedListsPartial(string SortCol, string SortDir, [FromBody] List<Booklist> lists)
    {
        if (lists != null)
        {
            if (SortCol == "Name")
            {
                if (SortDir == "Asc")
                {
                    lists.Sort((a, b) => a.ListName.CompareTo(b.ListName));
                }
                else
                {
                    lists.Sort((b, a) => a.ListName.CompareTo(b.ListName));
                }
            }
            else if (SortCol == "Date")
            {
                //Note: Newly added lists will not have a CreateDate, so use Nullable compare to avoid fault
                if (SortDir == "Asc")
                {
                    lists.Sort((a, b) =>
                    {
                        var ret = Nullable.Compare<DateTime>(a.CreateDate, b.CreateDate);
                        if (ret == 0) ret = a.ListName.CompareTo((b.ListName));
                        return ret;

                    });
                }
                else
                {
                    lists.Sort((b, a) =>
                    {
                        var ret = Nullable.Compare<DateTime>(a.CreateDate, b.CreateDate);
                        if (ret == 0) ret = b.ListName.CompareTo((a.ListName));
                        return ret;
                    });
                }

            }
        }

        return Partial("_AssignedListsPartial", lists);
    }

    #endregion

    #region Genres
    public PartialViewResult OnPostAssignedGenresPartial([FromBody] List<Genre> genres)
    {
        return Partial("_AssignedGenresPartial", genres);
    }

    #endregion

    public async Task<PartialViewResult> OnPostBookCoverPartial([FromBody] BookCoverModel model)
    {
        model.Size = GetBase64ByteLength(model.bookCoverBase64.AsSpan());
        return Partial("_BookCoverPartial", model);
    }

    // Async method to download image bytes from a URL
    public static async Task<byte[]> GetImageBytesAsync(string imageUrl)
    {
        // Validate URL
        if (string.IsNullOrWhiteSpace(imageUrl))
            throw new ArgumentException("Image URL cannot be null or empty.");

        if (!Uri.TryCreate(imageUrl, UriKind.Absolute, out Uri uriResult) ||
            !(uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps))
            throw new ArgumentException("Invalid URL format. Must be HTTP or HTTPS.");

        try
        {
            using HttpClient client = new();
            // Optional: Set timeout
            client.Timeout = TimeSpan.FromSeconds(15);

            // Download image bytes
            byte[] imageBytes = await client.GetByteArrayAsync(uriResult);

            if (imageBytes.Length == 0)
                throw new Exception("Downloaded image is empty.");

            return imageBytes;
        }
        catch (HttpRequestException ex)
        {
            throw new Exception($"Error retrieving image: {ex.Message}", ex);
        }
        catch (TaskCanceledException)
        {
            throw new Exception("Image download timed out.");
        }
    }

    // Method to calculate the byte length of a Base64 string
    public static int? GetBase64ByteLength(ReadOnlySpan<char> base64)
    {
        // Strip data URI prefix if present (e.g., "data:image/png;base64,")
        int commaIndex = base64.IndexOf(',');
        if (commaIndex != -1)
        {
            base64 = base64[(commaIndex + 1)..];
        }

        base64 = base64.Trim();
        if (base64.IsEmpty) return null;

        int padding = 0;
        if (base64[^1] == '=') padding++;
        if (base64.Length > 1 && base64[^2] == '=') padding++;

        return (base64.Length * 3 / 4) - padding;
    }

    #endregion
}

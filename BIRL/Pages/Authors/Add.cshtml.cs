using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BIRL.Pages.Authors;

public class AddModel : BasePageModel
{
    public AddModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
    }

    [BindProperty(SupportsGet = true)]
    public Models.Authors Author { get; set; }

    [Display(Name = "Original Description")]
    public string OriginalDescription { get; set; }

    public void OnGet()
    {
    }
    public async Task<IActionResult> OnPostSave()
    {
        Author.OwnerId = ConfigOwner;

        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            _context.Authors.Add(Author);

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            ReportError(ex.Message, ex.InnerException.Message);

            return Page();
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new { Action = "Author Added" });

    }

    public void OnPostDeleteFootnotes()
    {
        Regex searchReferences = new(@"\[(\d)+\]|\[[a-z]\]|\[citation needed\]");
        Regex searchQuotes = new("\"[^\"]+\""); //Everything between quotes

        OriginalDescription = Author.Description;

        var quotes = searchQuotes.Matches(Author.Description); //Get the quotes

        if (quotes.Count > 0) //We got some
        {
            //Do not delete references inside of any quoted strings.

            StringBuilder description = new(Author.Description);

            const string placeholder = "Quote";
            int i = 1;

            //Strip out any quoted strings, and leave placeholders for them

            foreach (Match quote in quotes)
            {
                description.Replace(quote.Value, $"{placeholder}{i}");
                i++;
            }

            //Delete references from what remains

            StringBuilder description2 = new(searchReferences.Replace(description.ToString(), string.Empty));

            //Now put the quoted strings back in

            i = 1;

            foreach (Match quote in quotes)
            {
                description2.Replace($"{placeholder}{i}", quote.Value);
                i++;
            }

            Author.Description = description2.ToString();
        }
        else //No quoted strings
        {
            Author.Description = searchReferences.Replace(Author.Description, string.Empty);
        }

        ModelState["Author.Description"].AttemptedValue = Author.Description; //Allow the TextArea to receive the update
    }

}

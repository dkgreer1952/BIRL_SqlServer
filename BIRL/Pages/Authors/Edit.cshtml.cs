using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace BIRL.Pages.Authors;

public class EditModel : BasePageModel
{
    public EditModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
    }

    [BindProperty(SupportsGet = true)]
    public Models.Authors Author { get; set; }

    [Display(Name = "Original Description")]
    public string OriginalDescription { get; set; }

    public async Task<IActionResult> OnGetAsync(int AuthorId, string OwnerId)
    {
        Author = await _context.Authors.FindAsync(AuthorId, OwnerId);

        if (Author == null)
        {
            ReportError($"Author with id: {AuthorId} was not found!");
            return Page();
        }

        var isAuthorized = await AuthorizationService.AuthorizeAsync(
                                        User, Author,
                                        BIRLOperations.Update);
        if (!isAuthorized.Succeeded)
        {
            return Forbid();
        }

        return Page();
    }
    public async Task<IActionResult> OnPostSave()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            _context.Attach(Author).State = EntityState.Modified;

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            if (!AuthorExists(Author.AuthorId, Author.OwnerId))
            {
                ReportError($"Author with id: {Author.AuthorId} was deleted by another process.", ex.Message);
                return Page();
            }
            else
            {
                throw;
            }
        }
        catch (DbUpdateException ex)
        {
            ReportError(ex.Message, ex.InnerException.Message);
            return Page();
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new { Action = "Author Updated" });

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

    private bool AuthorExists(int AuthorId, string OwnerId)
    {
        return _context.Authors.Any(a => a.AuthorId.Equals(AuthorId) && a.OwnerId.Equals(OwnerId));
    }
}


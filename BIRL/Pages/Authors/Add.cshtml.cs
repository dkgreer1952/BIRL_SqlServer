using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace BIRL.Pages.Authors;

public class AddModel : BasePageModel
{
    public AddModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
    }

    [BindProperty(SupportsGet = true)]
    public Models.Authors Author { get; set; }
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
        Author.Description = Regex.Replace(Author.Description, @"\[(\d)+\]|\[[a-z]\]|\[citation needed\]", string.Empty);
        ModelState["Author.Description"].AttemptedValue = Author.Description; //Allow the TextArea to receive the update
    }

}

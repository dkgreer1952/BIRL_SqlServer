using System.Text.RegularExpressions;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;

namespace BIRL.Pages.Authors;

public class AddEditBaseModel : BasePageModel
{
    [BindProperty(SupportsGet = true)]
    public Models.Authors Author { get; set; }

    [Display(Name = "Original Description")]
    public string OriginalDescription { get; set; }

    public string Mode;

    [BindProperty(SupportsGet = true)]
    public string txtDirty { get; set; }


    public AddEditBaseModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
        txtDirty = "false";
    }

    private void DeleteFootnotes()
    {
        if (string.IsNullOrEmpty(Author.Description))
        {
            return; //Nothing to do
        }

        OriginalDescription = Author.Description;

        Regex searchReferences = new(@"\[(\d)+\]|\[[a-z]\]|\[citation needed\]");
        Regex searchQuotes = new("\"[^\"]+\""); //Everything between quotes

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

        txtDirty = "true";
    }

    public void OnPostDeleteFootnotes()
    {
        DeleteFootnotes();

        ModelState["Author.Description"].AttemptedValue = Author.Description; //Allow the TextArea to receive the update
    }

}

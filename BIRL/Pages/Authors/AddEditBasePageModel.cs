using System.Text.RegularExpressions;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BIRL.Pages.Authors;

public partial class AddEditBasePageModel : BasePageModel
{

    [BindProperty(SupportsGet = true)]
    public Author Author { get; set; }

    [Display(Name = "Original Description")]
    public string OriginalDescription { get; set; }
    public bool DeleteFootnotesClicked { get; set; }
    public bool DescriptionChanged { get; set; }

    public string Mode;

    [GeneratedRegex("\\[(\\d)+\\]|\\[[a-z]\\]|\\[citation needed\\]")]
    private static partial Regex RegexReferences();

    [GeneratedRegex("\"[^\"]+\"")]
    private static partial Regex RegexQuotes();


    public AddEditBasePageModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
    }

    private void DeleteFootnotes()
    {
        DeleteFootnotesClicked = true;

        if (string.IsNullOrEmpty(Author.Description))
        {
            return; //Nothing to do
        }

        OriginalDescription = Author.Description;

        Regex searchReferences = RegexReferences();
        Regex searchQuotes = RegexQuotes(); //Everything between quotes

        var quotes = searchQuotes.Matches(Author.Description); //Get the quotes

        if (quotes.Count > 0) //We got some
        {
            //Do not delete references inside of any quoted strings.

            StringBuilder description = new(Author.Description);

            const string placeholder = "Quote";
            int i = 1;

            //Strip out any quoted strings, and leave placeholders for them

            foreach (var quote in quotes.Cast<Match>())
            {
                description.Replace(quote.Value, $"{placeholder}{i:000}");
                i++;
            }

            string NoQuotes = description.ToString();

            if (searchReferences.Matches(NoQuotes).Count > 0)
            {
                //Delete references from what remains

                StringBuilder description2 = new(searchReferences.Replace(NoQuotes, string.Empty));

                //Now put the quoted strings back in

                i = 1;

                foreach (var quote in quotes.Cast<Match>())
                {
                    description2.Replace($"{placeholder}{i:000}", quote.Value);
                    i++;
                }

                Author.Description = description2.ToString();

                DescriptionChanged = true;

                SetDirty();
            }
        }
        else if (searchReferences.Matches(Author.Description).Count > 0) //No quoted strings, but there are references
        {
            Author.Description = searchReferences.Replace(Author.Description, string.Empty);

            DescriptionChanged = true;

            SetDirty();
        }
    }

    public void OnPostDeleteFootnotes()
    {
        DeleteFootnotes();

        ModelState["Author.Description"].AttemptedValue = Author.Description; //Allow the TextArea to receive the update
    }

}

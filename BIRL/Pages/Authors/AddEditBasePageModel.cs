using System.Text.RegularExpressions;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BIRL.Pages.Authors;

public class AddEditBasePageModel : BasePageModel
{
    static public class DescriptionStates
    {
        public const byte DeleteFootnotesClicked = 0b01;
        public const byte DescriptionChanged = 0b10;
    }

    [BindProperty(SupportsGet = true)]
    public Models.Authors Author { get; set; }

    [Display(Name = "Original Description")]
    public string OriginalDescription { get; set; }
    public byte DescriptionState { get; set; }

    public string Mode;

    public AddEditBasePageModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
        DescriptionState = 0;
    }

    private void DeleteFootnotes()
    {
        DescriptionState |= DescriptionStates.DeleteFootnotesClicked;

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

                foreach (Match quote in quotes)
                {
                    description2.Replace($"{placeholder}{i:000}", quote.Value);
                    i++;
                }

                Author.Description = description2.ToString();

                DescriptionState |= DescriptionStates.DescriptionChanged;

                SetDirty();
            }
        }
        else if (searchReferences.Matches(Author.Description).Count > 0) //No quoted strings, but there are references
        {
            Author.Description = searchReferences.Replace(Author.Description, string.Empty);

            DescriptionState |= DescriptionStates.DescriptionChanged;

            SetDirty();
        }
    }

    public void OnPostDeleteFootnotes()
    {
        DeleteFootnotes();

        ModelState["Author.Description"].AttemptedValue = Author.Description; //Allow the TextArea to receive the update
    }

}

using System.Text.RegularExpressions;
using System.ComponentModel.DataAnnotations;
using System.Text;
using BIRL_Lib;

namespace BIRL.Pages.Authors;

public partial class BaseAuthorsPageModel : BasePageModel
{

    [BindProperty(SupportsGet = true)]
    public Author Author { get; set; }

    [Display(Name = "Original Description")]
    public string OriginalDescription { get; set; }
    public bool DeleteFootnotesClicked { get; set; }
    public bool DescriptionChanged { get; set; }

    public string Mode;

    //Find all references that are NOT inside quoted strings
    [GeneratedRegex("(\\[(\\d)+\\]|\\[[a-z]\\]|\\[citation needed\\])(?=(?:[^\"]*\"[^\"]*\")*[^\"]*\\Z)",
        RegexOptions.IgnoreCase, "en-US")]
    private static partial Regex RegexReferences();

    [GeneratedRegex("\"[^\"]+\"")]
    private static partial Regex RegexQuotes();


    public BaseAuthorsPageModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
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

        //Clean up apostrophes and quotes, and delete references outside of quoted strings

        Author.Description = RegexReferences().Replace(StringOps.Process(Author.Description), string.Empty);

        if (DescriptionChanged = Author.Description != OriginalDescription)
        {
            SetDirty();
        }
    }

    public void OnPostDeleteFootnotes()
    {
        DeleteFootnotes();

        ModelState["Author.Description"].AttemptedValue = Author.Description; //Allow the TextArea to receive the update
    }

}

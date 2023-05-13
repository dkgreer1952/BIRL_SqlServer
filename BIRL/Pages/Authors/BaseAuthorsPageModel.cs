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
    public bool DeleteReferencesClicked { get; set; }
    public bool DescriptionChanged { get; set; }

    public string Mode;

    [GeneratedRegex(
        @"(\[(\d)+\]|\[[a-z]\]|\[\s*\bcitation\s+\bneeded\b\s*\]) # Find all references
        (?=(?:[^""]*""[^""]*"")*[^""]*\Z)           # that are NOT inside quoted strings
        ",
        RegexOptions.IgnoreCase | RegexOptions.IgnorePatternWhitespace, "en-US"
    )]
    private static partial Regex RegexReferences();

    [GeneratedRegex("\"[^\"]+\"")]
    private static partial Regex RegexQuotes();


    public BaseAuthorsPageModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
    }

    private void DeleteReferences()
    {
        DeleteReferencesClicked = true;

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

    public void OnPostDeleteReferences()
    {
        DeleteReferences();

        ModelState["Author.Description"].AttemptedValue = Author.Description; //Allow the TextArea to receive the update
    }

}

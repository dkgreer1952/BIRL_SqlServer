using BIRL_Lib;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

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
        @"
        (                                               # begin group
        \[(\d)+\]                                       # Find all references of the form [d] (d is any number)
        |                                               # or...
        \[[a-z]\]                                       # Find all references of the form [c] (c is a single letter)
        |                                               # or...
        \[\s*\bcitation\s+\bneeded\b\s*\]               # Find [citation needed]
        )                                               # end group
        (?=(?:[^""]*""[^""]*"")*[^""]*\Z)               # that are NOT inside quoted strings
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

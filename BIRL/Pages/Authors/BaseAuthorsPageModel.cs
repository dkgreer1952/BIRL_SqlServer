using BIRL_Lib;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace BIRL.Pages.Authors;

public partial class BaseAuthorsPageModel : BasePageModel
{
    public BaseAuthorsPageModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options) 
        : base(context, configuration, authorizationService, options) { }

    [BindProperty(SupportsGet = true)]
    public Author Author { get; set; }
    public int NumBooks { get; set; }


    [Display(Name = "Original Description")]
    public string OriginalDescription { get; set; }
    public bool DeleteReferencesClicked { get; set; }
    public bool DescriptionChanged { get; set; }
    public bool QuotesVerified { get; set; }

    [GeneratedRegex(
        @"
        (                                               # begin group
        \[(\d)+\]                                       # Find all references of the form [d] (d is any number)
        |                                               # or...
        \[[a-z]\]                                       # Find all references of the form [c] (c is a single letter)
        |                                               # or...
        \[\s*\bcitation\s+\bneeded\b\s*\]               # Find [citation needed]
        |                                               # or...
        \[\s*\bcircular\s+\breference\b\s*\]            # Find [circular reference]
        )                                               # end group
        (?=(?:[^""]*""[^""]*"")*[^""]*\Z)               # that are NOT inside quoted strings
        ",
        RegexOptions.IgnoreCase | RegexOptions.IgnorePatternWhitespace, "en-US"
    )]
    private static partial Regex RegexReferences();

    private void DeleteReferences()
    {
        DeleteReferencesClicked = true;
        QuotesVerified = true;

        if (string.IsNullOrEmpty(Author.Description))
        {
            return; //Nothing to do
        }

        OriginalDescription = Author.Description;

        string d1 = StringOps.Process(Author.Description); //Clean up apostrophes and quotes

        QuotesVerified = d1.Count(q => q == '"') % 2 == 0; //Ensure even number of double quotes

        if (QuotesVerified)
        {
            Author.Description = RegexReferences().Replace(d1, string.Empty); //and delete references outside of quoted strings
        }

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

    public PartialViewResult OnGetNumBooksPartial()
    {
        NumBooks = _context.BooksAuthorsLinks.AsNoTracking().Where(l => l.OwnerId == Author.OwnerId && l.AuthorId == Author.AuthorId).Count();

        return Partial("_NumBooksPartial", this);
    }

}

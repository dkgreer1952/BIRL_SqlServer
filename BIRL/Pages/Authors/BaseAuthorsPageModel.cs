using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace BIRL.Pages.Authors;

public static partial class Refs
{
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
        |                                               # or:
        [`‘’“”]                                         # descriptions containing unicode apostrophes or quotes
        ",
        RegexOptions.IgnoreCase | RegexOptions.IgnorePatternWhitespace, "en-US"
    )]
    public static partial Regex RegexReferences();

    public static (string outstr, bool QuotesVerified) StripRefs(string instr)
    {
        string d1 = StringOps.Process(instr); //Clean up apostrophes and quotes

        bool QuotesVerified = d1.Count(q => q == '"') % 2 == 0; //Ensure even number of double quotes

        //and delete references outside of quoted strings
        return QuotesVerified ? (RegexReferences().Replace(d1, string.Empty), QuotesVerified) : (d1, QuotesVerified);
    }
}

public partial class BaseAuthorsPageModel : BasePageModel
{
    public BaseAuthorsPageModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options, ILogger logger)
        : base(context, configuration, authorizationService, options, logger) { }

    [BindProperty(SupportsGet = true)]
    public Author Author { get; set; }

    [BindProperty]
    public string ChangeCheckStr { get; set; }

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

    private string StripRefs(string instr)
    {
        string d1 = StringOps.Process(instr); //Clean up apostrophes and quotes

        QuotesVerified = d1.Count(q => q == '"') % 2 == 0; //Ensure even number of double quotes

        //and delete references outside of quoted strings
        return QuotesVerified ? RegexReferences().Replace(d1, string.Empty) : d1;
    }

    private void DeleteReferences()
    {
        DeleteReferencesClicked = true;
        QuotesVerified = true;

        if (string.IsNullOrEmpty(Author.Description))
        {
            return; //Nothing to do
        }

        OriginalDescription = Author.Description;

        var result = Refs.StripRefs(Author.Description);

        Author.Description = result.outstr;

        QuotesVerified = result.QuotesVerified;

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

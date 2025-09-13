using Microsoft.AspNetCore.Mvc.Rendering;

namespace BIRL.Pages.Booklists;

public class BooklistBasePageModel : BasePageModel
{

    protected static readonly string[] YesOrNo = ["no", "yes"];

    public SelectList statusList { get; set; }

    [BindProperty(SupportsGet = true)]
    public List booklist { get; set; }

    [BindProperty]
    public string ChangeCheckStr { get; set; }

    public BooklistBasePageModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options, ILogger logger)
        : base(context, configuration, authorizationService, options, logger) { }

}

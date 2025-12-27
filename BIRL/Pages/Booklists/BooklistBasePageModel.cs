using Microsoft.AspNetCore.Mvc.Rendering;

namespace BIRL.Pages.Booklists;

public class QtyElement
{
    public int Listid { get; set; }

    public int Rank { get; set; }

    public int? Qty { get; set; }

    public string Ownerid { get; set; }
}

public class BooklistBasePageModel : BasePageModel
{

    protected static readonly string[] YesOrNo = ["no", "yes"];

    public SelectList statusList { get; set; }

    [BindProperty(SupportsGet = true)]
    public List booklist { get; set; }

    [BindProperty]
    public string ChangeCheckStr { get; set; }
    public List<QtyElement> qtys { get; set; } = [];

    [BindProperty]
    public string jsonQtys { get; set; }

    public BooklistBasePageModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options, ILogger logger)
        : base(context, configuration, authorizationService, options, logger) { }

    public PartialViewResult OnPostShowQtysPartial([FromBody] List<QtyElement> Qtys)
    {
        return Partial("_QtysPartial", Qtys);
    }
}

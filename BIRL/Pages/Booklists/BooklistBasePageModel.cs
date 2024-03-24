using Microsoft.AspNetCore.Mvc.Rendering;

namespace BIRL.Pages.Booklists;

public class BooklistBasePageModel : BasePageModel
{

    protected static readonly string[] YesOrNo = ["no", "yes"];

    public SelectList statusList { get; set; }

    [BindProperty]
    public List booklist { get; set; }
    public BooklistBasePageModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options) 
        : base(context, configuration, authorizationService, options) { }

}

using Microsoft.AspNetCore.Mvc.Rendering;

namespace BIRL.Pages.Booklists;

public class BooklistBasePageModel : BasePageModel
{
    public SelectList statusList { get; set; }

    [BindProperty]
    public List booklist { get; set; }
    public BooklistBasePageModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService) { }

}

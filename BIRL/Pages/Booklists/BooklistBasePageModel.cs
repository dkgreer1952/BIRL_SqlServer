using Microsoft.AspNetCore.Mvc.Rendering;

namespace BIRL.Pages.Booklists;

public class BooklistBasePageModel : BasePageModel
{
    protected const string sql = "SELECT [l].* FROM [Lists] AS [l]\r\n" +
        "WHERE [l].[OwnerId] = @OwnerId\r\n" +
        "AND [l].[Status] IS NOT NULL AND NOT ([l].[Status] IN ('yes', 'no'))";
    public SelectList statusList { get; set; }

    [BindProperty]
    public List booklist { get; set; }
    public BooklistBasePageModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService) { }

}

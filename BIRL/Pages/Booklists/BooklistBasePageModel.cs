namespace BIRL.Pages.Booklists
{
    public class BooklistBasePageModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : BasePageModel(context, configuration, authorizationService)
    {
        [BindProperty(SupportsGet = true)]
        public List booklist { get; set; }

    }
}

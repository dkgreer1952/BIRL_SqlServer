namespace BIRL.Pages.Booklists
{
    public class BooklistBasePageModel : BasePageModel
    {
        public BooklistBasePageModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService)
            : base(context, configuration, authorizationService)
        {

        }

        [BindProperty(SupportsGet = true)]
        public List booklist { get; set; }

        public string Mode;
    }
}

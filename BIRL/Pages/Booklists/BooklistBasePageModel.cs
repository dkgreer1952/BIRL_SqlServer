using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace BIRL.Pages.Booklists;

public class BooklistBasePageModel : BasePageModel
{
    [BindProperty]
    [Display(Name = "Completed")]
    public string statusPick { get; set; }

    public SelectList statusList { get; set; }

    [BindProperty]
    public List booklist { get; set; }
    public BooklistBasePageModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService) { }

}

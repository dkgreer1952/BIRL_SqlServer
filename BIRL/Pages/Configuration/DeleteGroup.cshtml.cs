namespace BIRL.Pages.Configuration;

[BindProperties]
public class DeleteGroupModel : BasePageModel
{
    public DeleteGroupModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, ILogger<DeleteGroupModel> logger)
        : base(context, configuration, authorizationService, logger) { }
    public FilterGroups Group { get; set; }
    public string Ownerid { get; set; }
    public int Groupid { get; set; }
    public IActionResult OnGet(string OwnerId, int GroupId)
    {
        Ownerid = OwnerId;
        Groupid = GroupId;

        //If you're not an Administrator, you can only delete your own filter groups

        if (!User.IsInRole(Constants.AdministratorsRole) && OwnerId != ConfigOwner)
        {
            //Someone is trying to hack the url

            return StatusCode(StatusCodes.Status403Forbidden);
        }

        Group = _context.FilterGroups.Where(g => g.OwnerId == OwnerId && g.GroupId == GroupId).FirstOrDefault();

        return Page();

    }

    public async Task<IActionResult> OnPostAsync()
    {
        try
        {
            if ((Group = await _context.FilterGroups.FindAsync(Groupid, Ownerid)) is not null)
            {
                _context.FilterGroups.Remove(Group);

                await _context.SaveChangesAsync();
            }
            else
            {
                ShowError($"Group id: {Groupid} not found!");
            }
        }
        catch (Exception ex)
        {
            ShowError(ex.Message, ex.InnerException?.Message);
            _logger.LogError(ex, ex.Message + " Details: {details}", ex.InnerException?.Message);

            return Page();
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new  BCMessage { Item = DataItems.FilterGroup, Action = DataActions.Deleted });

    }
}

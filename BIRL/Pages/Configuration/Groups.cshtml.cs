namespace BIRL.Pages.Configuration;

[BindProperties]
public class GroupsModel : BasePageModel
{
    public GroupsModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService)
    : base(context, configuration, authorizationService)
    {
    }

    public List<FilterGroups> Groups { get; set; }
    public string FormOwner { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        FormOwner = ConfigOwner;

        var qryFilter = from s in _context.Birlconfigs
                        where s.OwnerId.Equals(FormOwner)
                        && s.Configcategory.Equals("FILTER")
                        orderby s.ConfigKey
                        select s;

        var configRec = qryFilter.AsNoTracking().FirstOrDefault();

        var isAuthorized = await AuthorizationService.AuthorizeAsync(
                                        User, configRec,
                                        BIRLOperations.Update);
        if (!isAuthorized.Succeeded)
        {
            return RedirectToPage("/Errors/Forbid",
                new
                {
                    Message = "Set Data Owner to your ID before attempting to access Configuration"
                });
        }

        Groups = await _context.FilterGroups.Where(g => g.OwnerId == FormOwner)
            .OrderBy(g => g.SortOrder)
            .ThenBy(g => g.GroupName).ToListAsync();

        return Page();
    }

    public async Task<IActionResult> OnPostSaveAsync()
    {
        IQueryable<FilterGroups> qryGroups = from g in _context.FilterGroups
                                            where g.OwnerId == FormOwner
                                            select g;
        try
        {
            foreach (FilterGroups group in Groups)
            {
                var dbGroup = qryGroups.Where(g => g.GroupId == group.GroupId).FirstOrDefault();
                if (dbGroup != null)
                {
                    dbGroup.SortOrder = group.SortOrder;
                    dbGroup.GroupName = group.GroupName;
                }
                else
                {
                    _context.FilterGroups.Add(new()
                    {
                        GroupId = group.GroupId,
                        GroupName = group.GroupName,
                        SortOrder = group.SortOrder,
                        OwnerId = group.OwnerId
                    });
                }
            }

            var qryIds = from f in Groups
                         select f.GroupId;

            var GroupIds = qryIds.ToList();

            var qryGroupsToDelete = from f in _context.FilterGroups
                                     where f.OwnerId == FormOwner
                                     && !GroupIds.Contains(f.GroupId)
                                     select f;

            _context.FilterGroups.RemoveRange(qryGroupsToDelete);


            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            ReportError(ex.Message, ex.InnerException.Message);
            return Page();
        }
        catch (Exception ex)
        {
            ReportError(ex.Message, ex.InnerException.Message);

            return Page();
        }

        return LocalRedirect("~/Configuration/Groups");
    }

    public void OnPostAddGroup()
    {

        Groups.Insert(1, new()
        {
            OwnerId = FormOwner,
            SortOrder = 50
        });

        SetDirty();

    }
}

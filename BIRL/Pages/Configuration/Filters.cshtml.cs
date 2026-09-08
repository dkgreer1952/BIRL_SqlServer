namespace BIRL.Pages.Configuration;

class FilterUpdate
{
    public int Order { get; set; }
    public string Description { get; set; }
    public string Query { get; set; }
}

class FilterGroupUpdate
{
    public int Order { get; set; }
    public string GroupName { get; set; }
}

public class FiltersModel : BasePageModel
{
    public FiltersModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options, ILogger<FiltersModel> logger)
        : base(context, configuration, authorizationService, options, logger)
    {
    }

    public bool chkShowFilterGroup { get; private set; }
    public List<FilterGroups> Groups { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        chkShowFilterGroup = _options.ShowFilterGroup;

        //If you're not an Administrator, you can only edit your own filters

        Groups = [];

        Groups = await _context.FilterGroups.AsNoTracking()
            .OrderBy(g => g.SortOrder).ThenBy(g => g.GroupName)
            .Include(f => f.Filters.OrderBy(f => f.SortOrder).ThenBy(f => f.Description))
            .Where(g => g.OwnerId == ConfigOwner)
            .ToListAsync();

        return Page();
    }

    public PartialViewResult OnGetGroupFilters(string ownerId, int groupId)
    {
        var filters = _context.Filters.AsNoTracking()
            .Where(f => f.OwnerId == ownerId && f.GroupId == groupId)
            .OrderBy(f => f.SortOrder).ThenBy(f => f.Description)
            .ToList();

        return Partial("_GroupFiltersPartial", filters);
    }
}

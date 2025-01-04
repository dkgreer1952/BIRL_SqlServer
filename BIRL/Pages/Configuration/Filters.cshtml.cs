using BIRL.Logger;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using System.Text.Json;

namespace BIRL.Pages.Configuration;

public class GroupEx : FilterGroups
{
    public GroupEx() : base()
    {
    }

    public GroupEx(FilterGroups group) : base()
    {
        GroupId = group.GroupId;
        GroupName = group.GroupName;
        SortOrder = group.SortOrder;
        OwnerId = group.OwnerId;
    }
    public int NextFilterId { get; set; }

    public List<FilterEx> LstFilterEx { get; set; }
}

public class FilterEx : Filters
{
    public FilterEx() { }

    public FilterEx(Filters filter)
    {
        FilterId = filter.FilterId;
        GroupId = filter.GroupId;
        SortOrder = filter.SortOrder;
        Description = filter.Description;
        Query = filter.Query;
        OwnerId = filter.OwnerId;
    }
    public SelectList GroupSelect { get; set; }
}

[BindProperties]
[RequestFormLimits(ValueCountLimit = 5000)]
public class FiltersModel : BasePageModel
{
    public FiltersModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, ILogger<FiltersModel> logger)
        : base(context, configuration, authorizationService, logger) { }
    public List<GroupEx> Groups { get; set; }
    public int nextGroupId { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        //If you're not an Administrator, you can only edit your own filters

        Groups = [];

        nextGroupId = _context.FilterGroups.Where(g => g.OwnerId == ConfigOwner).Select(g => g.GroupId).Max() + 1;

        var groups = await _context.FilterGroups.AsNoTracking().Where(g => g.OwnerId == ConfigOwner)
            .OrderBy(g => g.SortOrder)
            .ThenBy(g => g.GroupName).ToListAsync();

        IQueryable<Filters> qryFilters = from f in _context.Filters.AsNoTracking()
                                         where f.OwnerId == ConfigOwner
                                         orderby f.SortOrder, f.Description
                                         select f;

        var filters = await qryFilters.ToListAsync();

        foreach (var group in groups)
        {
            var groupFilters = filters.Where(f => f.GroupId == group.GroupId);

            GroupEx groupEx = new(group)
            {
                NextFilterId = groupFilters.Any() ? groupFilters.Select(f => f.FilterId).Max() + 1 : 1
            };

            Groups.Add(groupEx);

            //Load the Filters for this group

            foreach (var filter in groupFilters)
            {
                FilterEx filterEx = new(filter)
                {
                    GroupSelect = new(Groups, nameof(FilterGroups.GroupId), nameof(FilterGroups.GroupName))
                };

                groupEx.LstFilterEx ??= [];

                groupEx.LstFilterEx.Add(filterEx);
            }
        }

        return Page();
    }

    public async Task<IActionResult> OnPostSaveAsync()
    {
        var qryGroup = from g in _context.FilterGroups
                       where g.OwnerId == ConfigOwner
                       select g;
        try
        {
            foreach (var thegroup in Groups)
            {
                if (qryGroup.Where(g => g.GroupId == thegroup.GroupId).FirstOrDefault() is FilterGroups dbGroup)
                {
                    dbGroup.SortOrder = thegroup.SortOrder;
                    dbGroup.GroupName = thegroup.GroupName;

                    if (_context.Entry(dbGroup).State == EntityState.Modified)
                    {
                        dbGroup.ModDate = DateTime.Now;
                    }
                }
                else
                {
                    //New group
                    _context.FilterGroups.Add(thegroup);
                }

                IQueryable<Filters> qryFilter = from f in _context.Filters
                                                where f.OwnerId == ConfigOwner
                                                select f;

                if (thegroup.LstFilterEx is not null)
                {
                    foreach (var filter in thegroup.LstFilterEx)
                    {
                        if (filter.GroupId == thegroup.GroupId)
                        {
                            //Filter is being updated or added to the current group

                            if (qryFilter.Where(f =>
                                f.GroupId == thegroup.GroupId &&
                                f.FilterId == filter.FilterId).FirstOrDefault() is Filters dbFilter)
                            {
                                dbFilter.SortOrder = filter.SortOrder;
                                dbFilter.Description = filter.Description;
                                dbFilter.Query = filter.Query;

                                if (_context.Entry(dbFilter).State == EntityState.Modified)
                                {
                                    dbFilter.ModDate = DateTime.Now;
                                }
                            }
                            else
                            {
                                filter.FilterId = thegroup.NextFilterId++;

                                _context.Filters.Add(filter);
                            }
                        }
                        else //Filter is being moved to a different group
                        {
                            //Add it to new group

                            filter.FilterId = Groups.Find(g => g.GroupId == filter.GroupId).NextFilterId++;

                            _context.Filters.Add(filter);

                        }
                    }
                }

                //Updates and Adds complete.  Now check if there are any filters in the database
                //that are NOT in the filters list for this group, and delete them.

                if (thegroup.LstFilterEx is not null)
                {
                    var qryIds = from f in thegroup.LstFilterEx
                                 where f.GroupId == thegroup.GroupId
                                 select f.FilterId;

                    var FilterIds = qryIds.ToList();

                    var qryFiltersToDelete = from f in _context.Filters
                                             where f.OwnerId == ConfigOwner
                                             && f.GroupId == thegroup.GroupId
                                             && !FilterIds.Contains(f.FilterId)
                                             select f;

                    _context.Filters.RemoveRange(qryFiltersToDelete);
                }
                else
                {
                    var qryFiltersToDelete = from f in _context.Filters
                                             where f.OwnerId == ConfigOwner
                                             && f.GroupId == thegroup.GroupId
                                             select f;

                    _context.Filters.RemoveRange(qryFiltersToDelete);

                }
            }

            await _context.SaveChangesAsync(); //Commit everything to the database
        }
        catch (DbUpdateException ex)
        {
            if (ex.GetBaseException() is SqlException exInner)
            {
                ShowError(exInner.Message, exInner.InnerException?.Message);
                _logger.LogError(BIRLEventId.DbUpdateException, exInner, exInner.Message + " Details: {details}", exInner.InnerException?.Message);
            }
            else
            {
                ShowError(ex.Message, ex.InnerException?.Message);
                _logger.LogError(BIRLEventId.DbUpdateException, ex, ex.Message + " Details: {details}", ex.InnerException?.Message);
            }

            return Page();
        }
        catch (Exception ex)
        {
            ShowError(ex.Message, ex.InnerException?.Message);
            _logger.LogError(ex, ex.Message + " Details: {details}", ex.InnerException?.Message);

            return Page();
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = DataItems.Configuration, Action = "Updated" }); ;
    }

    public void OnPostAddGroup()
    {
        Groups.Insert(0, new()
        {
            GroupId = nextGroupId++,
            OwnerId = ConfigOwner,
            SortOrder = 50
        });

        SetDirty();

        RebuildGroupSelects();

        ModelState.Clear();

    }
    private void RebuildGroupSelects()
    {
        foreach (var group in Groups)
        {
            if (group.LstFilterEx is not null)
            {
                foreach (var filter in group.LstFilterEx)
                {
                    filter.GroupSelect = new(Groups, nameof(FilterGroups.GroupId), nameof(FilterGroups.GroupName));
                }
            }
        }
    }
    public void OnPostDeleteFilter(int GroupId, int FilterId)
    {
        var configFilter = _context.Options.Where(f => f.ConfigCategory == "FILTER" && f.ConfigKey == "BOOKS" && f.OwnerId == ConfigOwner).FirstOrDefault()?.ConfigValue;

        if (!string.IsNullOrEmpty(configFilter))
        {
            if (JsonSerializer.Deserialize<OptionBookFilter>(configFilter) is OptionBookFilter bookFilter)
            {
                if (bookFilter.GroupId == GroupId && bookFilter.FilterId == FilterId)
                {
                    //This is the active filter.  Warn the user and abort.
                    ShowError("Cannot delete the currently active filter.");

                    RebuildGroupSelects();

                    return;
                }

            }
        }

        if (Groups.Find(g => g.GroupId == GroupId) is GroupEx group)
        {
            if (group.LstFilterEx.Find(f => f.FilterId == FilterId) is FilterEx filter)
            {
                group.LstFilterEx.Remove(filter);
            }

        }

        RebuildGroupSelects();

        SetDirty();

        ModelState.Clear();
    }
    public void OnPostAddFilter(int ToGroup)
    {
        if (Groups.Find(g => g.GroupId == ToGroup) is GroupEx theGroup)
        {
            theGroup.LstFilterEx ??= [];

            theGroup.LstFilterEx.Insert(0, new()
            {
                GroupId = ToGroup,
                OwnerId = ConfigOwner,
                SortOrder = 50
            });

            RebuildGroupSelects();

            SetDirty();
        }


        ModelState.Clear();
    }
}

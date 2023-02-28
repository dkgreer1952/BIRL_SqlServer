using Microsoft.AspNetCore.Mvc.Rendering;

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
public class FiltersModel : BasePageModel
{
    public FiltersModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService)
    : base(context, configuration, authorizationService)
    {
    }

    public List<GroupEx> Groups { get; set; }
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

        Groups = new();

        var groups = await _context.FilterGroups.AsNoTracking().Where(g => g.OwnerId == FormOwner)
            .OrderBy(g => g.SortOrder)
            .ThenBy(g => g.GroupName).ToListAsync();

        IQueryable<Filters> qryFilters = from f in _context.Filters.AsNoTracking()
                                        where f.OwnerId == FormOwner
                                        orderby f.SortOrder, f.Description
                                        select f;

        foreach (var group in groups)
        {
            var qry = qryFilters.Where(f => f.GroupId == group.GroupId);

            GroupEx groupEx = new(group)
            {
                NextFilterId = qry.Any() ? qry.Select(f => f.FilterId).Max() + 1 : 1,
                LstFilterEx = new()
            };

            Groups.Add(groupEx);

            //Load the Filters for this group

            foreach (var filter in qry)
            {
                FilterEx filterEx = new(filter)
                {
                    GroupSelect = new(Groups, nameof(FilterGroups.GroupId), nameof(FilterGroups.GroupName))
                };

                groupEx.LstFilterEx.Add(filterEx);
            }
        }

        return Page();
    }

    public async Task<IActionResult> OnPostSaveAsync()
    {
        var qryGroup = from g in _context.FilterGroups
                       where g.OwnerId == FormOwner
                       select g;
        try
        {
            foreach (var thegroup in Groups)
            {
                var dbGroup = qryGroup.Where(g => g.GroupId == thegroup.GroupId).FirstOrDefault();

                if (dbGroup != null)
                {
                    dbGroup.SortOrder = thegroup.SortOrder;
                    dbGroup.GroupName = thegroup.GroupName;
                }
                else
                {
                    //New group
                    _context.FilterGroups.Add(thegroup);
                }

                IQueryable<Filters> qryFilter = from f in _context.Filters
                                               where f.OwnerId == FormOwner
                                               select f;

                if (thegroup.LstFilterEx != null)
                {
                    foreach (var filter in thegroup.LstFilterEx)
                    {
                        if (filter.GroupId == thegroup.GroupId)
                        {
                            //Filter is being updated or added to the current group

                            var dbFilter = qryFilter.Where(f =>
                                f.GroupId == thegroup.GroupId &&
                                f.FilterId == filter.FilterId).FirstOrDefault();

                            if (dbFilter != null) //Found it.  Update fields
                            {
                                dbFilter.SortOrder = filter.SortOrder;
                                dbFilter.Description = filter.Description;
                                dbFilter.Query = filter.Query;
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

                if (thegroup.LstFilterEx != null)
                {
                    var qryIds = from f in thegroup.LstFilterEx
                                 where f.GroupId == thegroup.GroupId
                                 select f.FilterId;

                    var FilterIds = qryIds.ToList();

                    var qryFiltersToDelete = from f in _context.Filters
                                             where f.OwnerId == FormOwner
                                             && f.GroupId == thegroup.GroupId
                                             && !FilterIds.Contains(f.FilterId)
                                             select f;

                    _context.Filters.RemoveRange(qryFiltersToDelete);
                }
                else
                {
                    var qryFiltersToDelete = from f in _context.Filters
                                             where f.OwnerId == FormOwner
                                             && f.GroupId == thegroup.GroupId
                                             select f;

                    _context.Filters.RemoveRange(qryFiltersToDelete);

                }
            }

            await _context.SaveChangesAsync(); //Commit everything to the database
        }
        catch (Exception ex)
        {
            ReportError(ex.Message, ex.InnerException?.Message);

            return Page();
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = DataItems.Configuration, Action = "Updated" }); ;
    }

    public void OnPostAddGroup()
    {
        int nextId = _context.FilterGroups.Where(g => g.OwnerId == FormOwner).Select(g => g.GroupId).Max() + 1;

        Groups.Insert(0, new()
        {
            GroupId = nextId,
            OwnerId = FormOwner,
            SortOrder = 50,
            LstFilterEx = new()
        });

        SetDirty();

        RebuildGroupSelects();

        ModelState.Clear();

    }
    private void RebuildGroupSelects()
    {
        foreach (var group in Groups)
        {
            if (group.LstFilterEx != null)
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
        var config = _context.Birlconfigs.Where(f => f.Configcategory == "FILTER" && f.ConfigKey == "BOOKS" && f.OwnerId == FormOwner).FirstOrDefault();

        var configFilter = config?.ConfigValue;

        if (!string.IsNullOrEmpty(configFilter))
        {
            string[] configValues = configFilter.Split('/', StringSplitOptions.TrimEntries);

            if (configValues.Length == 2 && int.TryParse(configValues[0], out int groupId) && int.TryParse(configValues[1], out int filterId))
            {
                if (groupId == GroupId && filterId == FilterId)
                {
                    //This is the active filter.  Warn the user and abort.
                    ReportError("Cannot delete the currently active filter.");

                    RebuildGroupSelects();

                    return;
                }
            }
        }

        var group = Groups.Find(g => g.GroupId == GroupId);

        if (group != null)
        {
            var filter = group.LstFilterEx.Find(f => f.FilterId == FilterId);

            if (filter != null)
            {
                group.LstFilterEx.Remove(filter);
            }

        }

        RebuildGroupSelects();

        SetDirty();

        ModelState.Clear();
    }
    public void OnPostAddFilter(int groupId)
    {
        //groupId will always be 1 as filters are always initially inserted into the default group

        var theGroup = Groups.Find(g => g.GroupId == groupId);

        if (theGroup != null)
        {
            theGroup.LstFilterEx ??= new();

            theGroup.LstFilterEx.Insert(0, new()
            {
                GroupId = groupId,
                OwnerId = FormOwner,
                SortOrder = 50
            });

            RebuildGroupSelects();

            SetDirty();
        }


        ModelState.Clear();
    }
}

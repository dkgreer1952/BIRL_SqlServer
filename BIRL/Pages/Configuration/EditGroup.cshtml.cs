
using BIRL.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using System.Text.RegularExpressions;

namespace BIRL.Pages.Configuration;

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
        CreateDate = filter.CreateDate;
        ModDate = filter.ModDate;
    }
    public SelectList GroupSelect { get; set; }
}
internal class MaxFilterId
{
    public int GroupId { get; set; }
    public int FilterId { get; set; }
}

[BindProperties]
public class EditGroupModel : BasePageModel
{
    public EditGroupModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService)
        : base(context, configuration, authorizationService)
    {
    }

    public string Ownerid2 { get; set; }
    public int GroupId2 { get; set; }
    public string GroupName { get; set; }
    public List<FilterEx> Filters { get; set; }
    public List<FilterGroups> Groups { get; set; }
    public string PageTitle { get; set; }

    public async Task<IActionResult> OnGetAsync(string Ownerid, int GroupId)
    {
        Ownerid2 = Ownerid;
        GroupId2 = GroupId;
        FilterGroups group = await _context.FilterGroups.Where(g => g.OwnerId == Ownerid && g.GroupId == GroupId).FirstOrDefaultAsync();
        if (group != null)
        {
            GroupName = group.GroupName;

            PageTitle = $"Filter Group: {GroupName}";
        }
        else
        {
            ReportError($"Group with Ownerid {Ownerid} and GroupId {GroupId} not found");
        }

        Groups = _context.FilterGroups.Where(g => g.OwnerId == Ownerid)
            .OrderBy(g => g.SortOrder).ThenBy(g => g.GroupName)
            .ToList();

        var qryFilters = from f in _context.Filters
                         where f.OwnerId == Ownerid && f.GroupId == GroupId
                         orderby f.SortOrder, f.Description
                         select f;

        Filters = new();

        foreach (var filter in qryFilters)
        {
            Filters.Add(new(filter)
            {
                GroupSelect = new(Groups, nameof(FilterGroups.GroupId), nameof(FilterGroups.GroupName))
            });
        }

        return Page();
    }

    public async Task<IActionResult> OnPostSaveAsync()
    {
        //Get the next available FilterId for each group
        IQueryable<Filters> qryFilterIds = from f in _context.Filters
                                          where f.OwnerId == Ownerid2
                                          select f;

        List<MaxFilterId> MaxIds = new();

        try
        {
            foreach (var group in Groups)
            {
                var qryFilters = qryFilterIds.Where(f => f.GroupId == group.GroupId);

                MaxIds.Add(new()
                {
                    FilterId = qryFilters.Any() ? qryFilters.Select(f => f.FilterId).Max() + 1 : 1,
                    GroupId = group.GroupId
                });

            }

            foreach (var filter in Filters)
            {
                var dbFilter = _context.Filters.Where(
                    f => f.OwnerId == filter.OwnerId &&
                    f.GroupId == filter.GroupId &&
                    f.FilterId == filter.FilterId).FirstOrDefault();

                if (dbFilter != null) //Found it.  Update fields
                {
                    dbFilter.SortOrder = filter.SortOrder;
                    dbFilter.Description = filter.Description;
                    dbFilter.Query = filter.Query;
                }
                else //Filter not found
                {
                    //Add it

                    filter.FilterId = MaxIds.Find(f => f.GroupId == filter.GroupId).FilterId++; ;

                    _context.Filters.Add(filter);

                }
            }

            //Updates and Adds complete.  Now check if there are any filters in the database
            //That are not in the Filters list, and delete them.

            var qryIds = from f in Filters
                         where f.OwnerId == Ownerid2 && f.GroupId == GroupId2
                         select f.FilterId;

            var FilterIds = qryIds.ToList();

            var qryFiltersToDelete = from f in _context.Filters
                                     where f.OwnerId == Ownerid2 && f.GroupId == GroupId2
                                     && !FilterIds.Contains(f.FilterId)
                                     select f;

            _context.Filters.RemoveRange(qryFiltersToDelete);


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

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = DataItems.Configuration, Action = "Updated" });
    }

    public void OnPostDeleteFilter(int id)
    {
        var filter = Filters.Find(f => f.OwnerId == Ownerid2 && f.GroupId == GroupId2 && f.FilterId == id);

        var config = _context.Birlconfigs.Where(f => f.Configcategory == "FILTER" && f.ConfigKey == "BOOKS" && f.OwnerId == Ownerid2).FirstOrDefault();

        var configFilter = config?.ConfigValue;

        if (!string.IsNullOrEmpty(configFilter))
        {
            string[] configValues = configFilter.Split('/', StringSplitOptions.TrimEntries);

            if (configValues.Length == 2 && int.TryParse(configValues[0], out int groupId) && int.TryParse(configValues[1], out int filterId))
            {
                if (groupId == GroupId2 && filterId == id)
                {
                    //This is the active filter.  Warn the user and abort.
                    ReportError("Cannot delete the currently active filter.");
                    return;
                }
            }
        }

        if (filter != null)
        {
            Filters.Remove(filter);
        }

        //Rebuild the group select lists

        foreach (var filterEx in Filters)
        {
            filterEx.GroupSelect = new(Groups, nameof(FilterGroups.GroupId), nameof(FilterGroups.GroupName));
        }

        SetDirty();

        ModelState.Clear();
    }

    public void OnPostAddFilter()
    {
        Filters.Insert(0, new()
        {
            GroupId = GroupId2,
            OwnerId = Ownerid2,
            SortOrder = 50
        });

        //Rebuild the group select lists

        foreach (var filterEx in Filters)
        {
            filterEx.GroupSelect = new(Groups, nameof(FilterGroups.GroupId), nameof(FilterGroups.GroupName));
        }

        SetDirty();

        ModelState.Clear();
    }
}

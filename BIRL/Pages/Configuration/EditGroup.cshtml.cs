
namespace BIRL.Pages.Configuration
{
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
        public List<Filters> Filters { get; set; }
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

            var qryFilters = from f in _context.Filters
                             where f.OwnerId == Ownerid && f.GroupId == GroupId
                             orderby f.SortOrder, f.Description
                             select f;

            if (await qryFilters.AnyAsync())
            {
                Filters = await qryFilters.ToListAsync();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostSaveAsync()
        {
            try
            {
                foreach (var filter in Filters)
                {
                    var dbFilter = _context.Filters.Where(
                        f => f.OwnerId == filter.OwnerId &&
                        f.GroupId == filter.GroupId &&
                        f.FilterId == filter.FilterId).FirstOrDefault();

                    if (dbFilter != null)
                    {
                        dbFilter.SortOrder = filter.SortOrder;
                        dbFilter.Description = filter.Description;
                        dbFilter.Query = filter.Query;
                    }
                    else
                    {
                        _context.Filters.Add(filter);
                    }
                }

                var qryIds = from f in Filters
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
                    if(groupId == GroupId2 && filterId == id)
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

            SetDirty();

            ModelState.Clear();
        }

        public void OnPostAddFilter()
        {
            Filters.Insert(0,new()
            {
                GroupId = GroupId2,
                OwnerId = Ownerid2,
                SortOrder = 50
            });

            SetDirty();

            ModelState.Clear();
        }
    }
}

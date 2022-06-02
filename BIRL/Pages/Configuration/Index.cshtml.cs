using System.Data;
using System.Globalization;
using System.Text;

namespace BIRL.Pages.Configuration;

public class ColumnSort
{
    public string ColumnName { get; set; }
    public string AscSort { get; set; }
    public string DescSort { get; set; }
}

public class IndexModel : BasePageModel
{
    public IndexModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService)
        : base(context, configuration, authorizationService)
    {
    }

    public List<string> Cols = new()
    {
        "DEFAULT",
        "BOOKID",
        "AUTHOR",
        "GENRE",
        "TITLE",
        "PUBLISHED",
        "HARDCOVER",
        "PAPERBACK",
        "KINDLE",
        "NOOK",
        "ACQUIRED",
        "READ"
    };

    public List<ColumnSort> SortList;
    public List<Filter> FilterList;

    [BindProperty(SupportsGet = true)]
    public bool chkDescriptions { get; set; }

    [BindProperty(SupportsGet = true)]
    public string showOptions { get; set; }

    [BindProperty(SupportsGet = true)]
    public string showFilterExamples { get; set; }

    [BindProperty(SupportsGet = true)]
    public string Banner { get; set; }

    [BindProperty(SupportsGet = true)]
    public string RowNum { get; set; }

    [BindProperty(SupportsGet = true)]
    public string ScrollPos { get; set; }

    [BindProperty(SupportsGet = true)]
    public string FormOwner { get; set; }


    //Initial load
    public async Task<IActionResult> OnGetAsync()
    {
        FormOwner = ConfigOwner;

        var qrySort = from s in _context.Birlconfigs
                      where s.OwnerId.Equals(FormOwner)
                      && s.Configcategory.Equals("SORT")
                      orderby s.ConfigKey
                      select s;

        var configRec = qrySort.AsNoTracking().FirstOrDefault();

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

        //Sorts

        SortList = new List<ColumnSort>();

        foreach (var col in Cols)
        {
            var qryAsc = qrySort.Where(s => s.Sortdir.Equals("ASC") && s.ConfigKey.Equals(col));
            var qryDesc = qrySort.Where(s => s.Sortdir.Equals("DESC") && s.ConfigKey.Equals(col));

            SortList.Add(new ColumnSort
            {
                ColumnName = col,
                AscSort = qryAsc.First().ConfigValue,
                DescSort = qryDesc.First().ConfigValue
            });
        }

        //Filters

        var qryFilters = from f in _context.Filters
                         where f.OwnerId.Equals(FormOwner)
                         orderby f.FilterId
                         select f;

        FilterList = new List<Filter>();

        foreach (var filter in qryFilters)
        {
            FilterList.Add(new Filter
            {
                FilterId = filter.FilterId,
                Description = filter.Description,
                Query = filter.Query
            });
        }

        //Options
        var qryDescriptions = from o in _context.Birlconfigs
                              where o.Configcategory.Equals("OPTION")
                              && o.OwnerId.Equals(FormOwner)
                              && o.ConfigKey.Equals("TOOLTIPS")
                              select o.ConfigValue;

        chkDescriptions = false;

        string Options = qryDescriptions.FirstOrDefault();

        if (!string.IsNullOrEmpty(Options))
        {
            chkDescriptions = Options.Equals("X");
        }

        var qryBanner = from o in _context.Birlconfigs
                        where o.Configcategory.Equals("OPTION")
                        && o.OwnerId.Equals("ALL")
                        && o.ConfigKey.Equals("BANNER")
                        select o.ConfigValue;

        showOptions = "false";
        showFilterExamples = "false";

        Banner = qryBanner.FirstOrDefault();

        return Page();
    }

    //Button clicked
    public async Task<IActionResult> OnPostAsync()
    {
        FilterList = new List<Filter>();
        SortList = new List<ColumnSort>();


        //Reload the content from the form values submitted
        foreach (var key in Request.Form.Keys)
        {
            if (key.StartsWith("filter.filterid"))
            {
                int filterid = int.Parse(Request.Form[key]);
                string filterdescription = Request.Form[$"filter.description.{filterid}"].ToString().Trim();
                string filterquery = Request.Form[$"filter.query.{filterid}"].ToString().Trim();

                FilterList.Add(new Filter
                {
                    FilterId = filterid,
                    Description = filterdescription,
                    Query = filterquery
                });
            }
            else if (key.StartsWith("sort.name"))
            {
                string sortname = Request.Form[key];
                string sortasc = Request.Form[$"sort.{sortname}.asc"];
                string sortdesc = Request.Form[$"sort.{sortname}.desc"];

                SortList.Add(new ColumnSort
                {
                    ColumnName = sortname,
                    AscSort = sortasc,
                    DescSort = sortdesc
                });
            }
        }

        //Data is loaded from the form.  Perform other processing as needed

        string Action = Request.Form["action"];

        if (!string.IsNullOrEmpty(Action))
        {
            if (Action.Equals("Save"))
            {
                //Make sure we don't have any duplicate filter descriptions before proceeding

                TextInfo textInfo = new CultureInfo("en-US", false).TextInfo;

                var dups = FilterList.GroupBy(d => textInfo.ToTitleCase(d.Description))
                           .Where(d => d.Count() > 1)
                           .Select(d => d.Key)
                           .ToList();

                if(dups.Count > 0)
                {
                    StringBuilder thedups = new();
                    foreach (var dup in dups)
                    {
                        thedups.Append($"{dup}, ");
                    }
                    ReportError("No duplicate descriptions allowed", thedups.ToString()[0..^2]);
                    return Page();
                }

                try
                {
                    var qryDeleteFilters = from f in _context.Filters
                                           where f.OwnerId.Equals(FormOwner)
                                           select f;

                    //Delete all the filters for this user...
                    _context.Filters.RemoveRange(qryDeleteFilters);

                    //Add the filters from the form

                    foreach (var filter in FilterList)
                    {
                        _context.Filters.Add(new Filter
                        {
                            FilterId = filter.FilterId+1,
                            Description = string.IsNullOrWhiteSpace(filter.Description) ? null : filter.Description,
                            Query = string.IsNullOrWhiteSpace(filter.Query) ? null : filter.Query,
                            OwnerId = FormOwner
                        });
                    }

                    //Update the column sort values

                    var qrySort = from s in _context.Birlconfigs
                                  where s.OwnerId.Equals(FormOwner)
                                  && s.Configcategory.Equals("SORT")
                                  orderby s.ConfigKey
                                  select s;


                    foreach (var col in Cols)
                    {
                        var query = SortList.Find(a => a.ColumnName.Equals(col));

                        var qryCol = qrySort.Where(c => c.ConfigKey.Equals(col) && c.Sortdir.Equals("ASC"));
                        qryCol.First().ConfigValue = query.AscSort;

                        qryCol = qrySort.Where(c => c.ConfigKey.Equals(col) && c.Sortdir.Equals("DESC"));
                        qryCol.First().ConfigValue = query.DescSort;
                    }

                    //Save the options

                    var qryToolTips = from o in _context.Birlconfigs
                                      where o.Configcategory.Equals("OPTION")
                                      && o.ConfigKey.Equals("TOOLTIPS")
                                      && o.OwnerId.Equals(FormOwner)
                                      select o;

                    var ToolTips = qryToolTips.FirstOrDefault();

                    if (ToolTips != null)
                    {
                        ToolTips.ConfigValue = chkDescriptions ? "X" : null;
                    }

                    var qryBanner = from o in _context.Birlconfigs
                                    where o.Configcategory.Equals("OPTION")
                                    && o.ConfigKey.Equals("BANNER")
                                    select o;

                    var BannerRec = qryBanner.FirstOrDefault();

                    if (BannerRec != null)
                    {
                        BannerRec.ConfigValue = Banner;
                    }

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

                return RedirectToPage("/ConfirmDatabaseOperation", new { Item = "Configuration", Action = "Updated" });

            }
            else if (Action.Equals("AddRow"))
            {
                //Rows are zero-based.  Insert a row below this one
                int iRow = int.Parse(RowNum);

                if (iRow == -1)
                {
                    foreach (var filter in FilterList)
                    {
                        filter.FilterId += 1;
                    }

                    FilterList.Insert(0, new Filter
                    {
                        FilterId = 0
                    });

                }
                else if (iRow == FilterList.Count-1)
                {
                    FilterList.Add(new Filter
                    {
                        FilterId = iRow + 1
                    });
                }
                else
                {
                    FilterList.Insert(iRow + 1, new Filter());

                    int i = 0;
                    foreach (var filter in FilterList)
                    {
                        filter.FilterId = i++;
                    }
                }
            }
            else if (Action.Equals("DelRow"))
            {
                //Rows are zero-based.  Delete this row
                int iRow = int.Parse(RowNum);

                FilterList.RemoveAt(iRow);

            }
            else if (Action.Equals("MoveRowUp"))
            {
                //Rows are zero-based.  Move this row up
                int iRow = int.Parse(RowNum);
                FilterList[iRow].FilterId = iRow - 1;
                FilterList[iRow - 1].FilterId = iRow;

                FilterList.Sort((a, b) => a.FilterId.CompareTo(b.FilterId));

            }
            else if (Action.Equals("MoveRowDown"))
            {
                //Rows are zero-based.  Move this row down
                int iRow = int.Parse(RowNum);

                FilterList[iRow].FilterId = iRow + 1;
                FilterList[iRow + 1].FilterId = iRow;

                FilterList.Sort((a, b) => a.FilterId.CompareTo(b.FilterId));
            }

        }

        return Page();
    }
}


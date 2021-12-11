using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using BIRL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace BIRL.Pages.Configuration
{
    public class ColumnSort
    {
        public string ColumnName { get; set; }
        public string AscSort { get; set; }
        public string DescSort { get; set; }
    }

    public class Filter
    {
        public int FilterID { get; set; }
        public string Description { get; set; }
        public string Query { get; set; }
    }
    public class IndexModel : BasePageModel
    {
        public IndexModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService)
            :base(context, configuration, authorizationService)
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
        public string txtDirty { get; set; }

        [BindProperty(SupportsGet = true)]
        public string RowNum { get; set; }

        [BindProperty(SupportsGet = true)]
        public string ScrollPos { get; set; }

        [BindProperty(SupportsGet = true)]
        public string FormOwner { get; set; }


        //Initial load
        public void OnGet()
        {
            FormOwner = ConfigOwner;

            //Sorts

            var qrySort = from s in _context.Birlconfig
                          where s.OwnerId.Equals(FormOwner)
                          && s.Configcategory.Equals("SORT")
                          orderby s.ConfigKey
                          select s;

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
                    FilterID = filter.FilterId,
                    Description = filter.Description,
                    Query = filter.Filter
                });
            }

            //Options
            var qryDescriptions = from o in _context.Birlconfig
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

            var qryBanner = from o in _context.Birlconfig
                            where o.Configcategory.Equals("OPTION")
                            && o.OwnerId.Equals("ALL")
                            && o.ConfigKey.Equals("BANNER")
                            select o.ConfigValue;

            showOptions = "false";
            showFilterExamples = "false";

            Banner = qryBanner.FirstOrDefault();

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
                    string filterdescription = Request.Form[$"filter.description.{filterid}"];
                    string filterquery = Request.Form[$"filter.query.{filterid}"];

                    FilterList.Add(new Filter
                    {
                        FilterID = filterid,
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
                    //All filters for this user...
                    var qryFilters = from f in _context.Filters
                                     where f.OwnerId.Equals(FormOwner)
                                     orderby f.FilterId
                                     select f;

                    try
                    {
                        //Add or update filters first...

                        foreach (var filter in FilterList)
                        {
                            var dbFilter = qryFilters.Where(f => f.Description.Equals(filter.Description)).FirstOrDefault();

                            if (dbFilter == null)
                            {
                                _context.Filters.Add(new Filters
                                {
                                    FilterId = filter.FilterID,
                                    Description = filter.Description,
                                    Filter = filter.Query,
                                    OwnerId = FormOwner
                                });
                            }
                            else
                            {
                                dbFilter.FilterId = filter.FilterID;
                                dbFilter.Filter = filter.Query;
                            }
                        }

                        //Now delete any filters from the database that are no longer in FilterList

                        foreach(var existingFilter in qryFilters)
                        {
                            if(!FilterList.Any(f => f.Description.Equals(existingFilter.Description)))
                            {
                                _context.Filters.Remove(existingFilter);
                            }
                        }

                        //Update the column sort values

                        var qrySort = from s in _context.Birlconfig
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

                        var qryToolTips = from o in _context.Birlconfig
                                          where o.Configcategory.Equals("OPTION")
                                          && o.ConfigKey.Equals("TOOLTIPS")
                                          && o.OwnerId.Equals(FormOwner)
                                          select o;

                        var ToolTips = qryToolTips.FirstOrDefault();

                        if (ToolTips != null)
                        {
                            ToolTips.ConfigValue = chkDescriptions ? "X" : null;
                        }

                        var qryBanner = from o in _context.Birlconfig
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
                        ReportError(ex.Message, ex.StackTrace);

                        return Page();
                    }

                    return RedirectToPage("/ConfirmDatabaseOperation", new { Action = "Configuration Updated" });

                }
                else if (Action.Equals("AddRow"))
                {
                    //Rows are zero-based.  Insert a row below this one
                    int iRow = int.Parse(Request.Form["RowNum"]);

                    if (iRow == -1)
                    {
                        foreach (var filter in FilterList)
                        {
                            filter.FilterID += 1;
                        }

                        FilterList.Insert(0, new Filter
                        {
                            FilterID = 0
                        });

                    }
                    else if (iRow == FilterList.Count - 1)
                    {
                        FilterList.Add(new Filter
                        {
                            FilterID = iRow + 1
                        });
                    }
                    else
                    {
                        FilterList.Insert(iRow + 1, new Filter());

                        int i = 0;
                        foreach (var filter in FilterList)
                        {
                            filter.FilterID = i++;
                        }
                    }
                }
                else if (Action.Equals("DelRow"))
                {
                    //Rows are zero-based.  Delete this row
                    int iRow = int.Parse(Request.Form["RowNum"]);

                    FilterList.RemoveAt(iRow);

                }
                else if (Action.Equals("MoveRowUp"))
                {
                    //Rows are zero-based.  Move this row up
                    int iRow = int.Parse(Request.Form["RowNum"]);
                    FilterList[iRow].FilterID = iRow - 1;
                    FilterList[iRow - 1].FilterID = iRow;

                    FilterList.Sort((a, b) => a.FilterID.CompareTo(b.FilterID));

                }
                else if (Action.Equals("MoveRowDown"))
                {
                    //Rows are zero-based.  Move this row down
                    int iRow = int.Parse(Request.Form["RowNum"]);

                    FilterList[iRow].FilterID = iRow + 1;
                    FilterList[iRow + 1].FilterID = iRow;

                    FilterList.Sort((a, b) => a.FilterID.CompareTo(b.FilterID));
                }

            }

            return Page();
        }
    }
}

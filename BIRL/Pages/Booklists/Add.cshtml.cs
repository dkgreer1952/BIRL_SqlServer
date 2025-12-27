using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BIRL.Pages.Booklists;

public class AddModel : BooklistBasePageModel
{
    public AddModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options, ILogger<AddModel> logger)
        : base(context, configuration, authorizationService, options, logger) { }
    public IActionResult OnGet()
    {
        _logger.LogInformation("AddBooklist opened");

        var OwnerLists = _context.Lists.Where(q => q.OwnerId == DataOwner);
        booklist.OwnerId = ConfigOwner;
        booklist.ListId = OwnerLists.Any() ? OwnerLists.Max(b => b.ListId) + 1 : 1;

        var qryStatus = from l in _context.Lists
                        where l.OwnerId == ConfigOwner
                        && l.Status != null
                        && !YesOrNo.Contains(l.Status)
                        select l.Status;

        List<string> list = [.. qryStatus.AsNoTracking().Distinct()];

        if (list.Count > 0)
        {
            statusList = new SelectList(list);
        }

        qtys = [];
        jsonQtys = JsonSerializer.Serialize(qtys);

        return Page();
    }
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var theLists = _context.Lists.Where(l => l.OwnerId.Equals(booklist.OwnerId));

        booklist.ListId = theLists.Any() ? theLists.Max(l => l.ListId) + 1 : 1;

        try
        {
            await _context.Lists.AddAsync(booklist);

            var jsonOptions = new JsonSerializerOptions
            {
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                WriteIndented = false,
                PropertyNameCaseInsensitive = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                NumberHandling = JsonNumberHandling.AllowReadingFromString
            };

            qtys = JsonSerializer.Deserialize<List<QtyElement>>(jsonQtys, jsonOptions);

            foreach (var qty in qtys)
            {
                _context.ListsQtys.Add(new()
                {
                    ListId = qty.Listid,
                    Rank = qty.Rank,
                    Qty = qty.Qty,
                    OwnerId = qty.Ownerid
                });
            }


            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            if (ex.GetBaseException() is SqlException exInner)
            {
                if (exInner.Number == 2627)
                {
                    ModelState.AddModelError("booklist.Listname", "Booklist name already exists");
                }
                else
                {
                    ShowError(exInner.Message, exInner.InnerException?.Message);
                }

                _logger.LogError(BIRLEventId.DbUpdateException, exInner, exInner.Message + " Details: {details}", exInner.InnerException?.Message);

            }
            else
            {
                ShowError(ex.Message, ex.InnerException?.Message);
                _logger.LogError(BIRLEventId.DbUpdateException, ex, ex.Message + " Details: {details}", ex.InnerException?.Message);
            }

            return Page();
        }

        return RedirectToPage(ConfirmPage, new BCMessage(DataItems.Booklist, DataActions.Added, booklist.ListId, booklist.OwnerId, booklist.ListName));
    }

}


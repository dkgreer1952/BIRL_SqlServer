global using ErrorType = (string property, string error);
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Text.Json;

namespace BIRL.Pages.Authors;

public class EditModel : BaseAuthorsPageModel
{
    public EditModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options, ILogger<EditModel> logger)
        : base(context, configuration, authorizationService, options, logger) { }
    public async Task<IActionResult> OnGetAsync(int AuthorId, string OwnerId)
    {
        _logger.LogInformation("Edit Author id={id}, owner={owner}", AuthorId, OwnerId);

        if ((Author = await _context.Authors.AsNoTracking().FirstOrDefaultAsync(a => a.OwnerId == OwnerId && a.AuthorId == AuthorId)) is null)
        {
            ShowError($"Author with id: {AuthorId} was not found!");
            Author = new(); //Satisfy the view
            return Page();
        }

        var isAuthorized = await _authorizationService.AuthorizeAsync(
                                        User, Author,
                                        BIRLOperations.Update);
        if (!isAuthorized.Succeeded)
        {
            return Forbid();
        }

        ChangeCheckStr = JsonSerializer.Serialize(Author.ChangeCheck);

        NumBooks = await _context.BooksAuthorsLinks.AsNoTracking().Where(l => l.OwnerId == Author.OwnerId && l.AuthorId == Author.AuthorId).CountAsync();

        return Page();
    }
    public async Task<IActionResult> OnPostSave()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        Author.AuthorName = StringOps.Process(Author.AuthorName);
        Author.Moddate = DateTime.Now;

        Author.ChangeCheck = JsonSerializer.Deserialize<byte[]>(ChangeCheckStr);

        //See if an author with this name already exists to preclude unique key exception

        var existingAuthor = await _context.Authors.AsNoTracking()
            .Where(a => a.AuthorName == Author.AuthorName && a.OwnerId == Author.OwnerId && a.AuthorId != Author.AuthorId).FirstOrDefaultAsync();

        if (existingAuthor is not null)
        {
            ModelState.AddModelError("Author.AuthorName", "Author already exists");
            return Page();
        }

        try
        {
            _context.Attach(Author).State = EntityState.Modified;

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            var entry = ex.Entries.Single();
            var errors = HandleAuthorConcurrency(entry);
            var author = entry.Entity as Author;

            ChangeCheckStr = JsonSerializer.Serialize(author.ChangeCheck);

            if (errors == null)
            {
                ShowError("This record was deleted since this form was loaded");
                return Page();
            }
            else if (errors.Count > 0)
            {
                ShowError("This record was updated since this form was loaded");

                foreach (var error in errors)
                {
                    ModelState.AddModelError($"Author.{error.property}", error.error);
                }

                return Page();
            }

            _logger.LogError(BIRLEventId.DbUpdateConcurrencyException, "Concurrency error while attempting to save author id: {id} ownerid: {owner}", Author.AuthorId, Author.OwnerId);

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

        return RedirectToPage(ConfirmPage, new BCMessage(DataItems.Author, DataActions.Updated, Author.AuthorId, Author.OwnerId, Author.AuthorName));
    }

    private List<ErrorType> HandleAuthorConcurrency(EntityEntry entry)
    {
        List<ErrorType> errors = [];

        var author = entry.Entity as Author ?? throw new NotSupportedException("Don't know how to handle concurrency conflicts for " +
            entry.Metadata.Name);

        var whatTheDatabaseHasNow = _context.Authors.AsNoTracking().FirstOrDefault(p => p.AuthorId == author.AuthorId && p.OwnerId == author.OwnerId);
        if (whatTheDatabaseHasNow == null) //Author was deleted
        {
            return null;
        }

        var otherUserData = _context.Entry(whatTheDatabaseHasNow);

        foreach (var property in entry.Metadata.GetProperties())
        {
            //var theOriginalValue = entry.Property(property.Name).OriginalValue;
            var otherUserValue = otherUserData.Property(property.Name).CurrentValue;
            var whatIWantedItToBe = entry.Property(property.Name).CurrentValue;

            if (property.Name == nameof(author.ChangeCheck))
            {
                //Sync the concurrency property so the exception is not thrown on next Save,
                //which will then overwrite otherUserData with current entry data
                entry.Property(property.Name).CurrentValue = otherUserValue;
            }
            else
            {
                if (whatIWantedItToBe != null && otherUserValue != null && !whatIWantedItToBe.Equals(otherUserValue))
                {
                    errors.Add(new(property.Name, $"updated to: {otherUserValue}"));
                }
                else if (whatIWantedItToBe == null ^ otherUserValue == null) //one is null and the other is not
                {
                    otherUserValue ??= "null";
                    errors.Add(new(property.Name, $"updated to: {otherUserValue}"));
                }
            }
        }

        return errors;
    }

}


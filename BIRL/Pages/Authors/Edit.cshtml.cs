global using ErrorType = (string property, string error);
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Text.Json;

namespace BIRL.Pages.Authors;

public class EditModel : BaseAuthorsPageModel
{
    public EditModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, ILogger<EditModel> logger)
        : base(context, configuration, authorizationService, logger) { }
    public async Task<IActionResult> OnGetAsync(int AuthorId, string OwnerId)
    {
        _logger.LogInformation("Edit Author id={id}, owner={owner}", AuthorId, OwnerId);

        if ((Author = await _context.Authors.FindAsync(AuthorId, OwnerId)) is null)
        {
            ShowError($"Author with id: {AuthorId} was not found!");
            return Page();
        }

        var isAuthorized = await _authorizationService.AuthorizeAsync(
                                        User, Author,
                                        BIRLOperations.Update);
        if (!isAuthorized.Succeeded)
        {
            return StatusCode(StatusCodes.Status403Forbidden);
        }

        ChangeCheckStr = JsonSerializer.Serialize(Author.ChangeCheck);

        NumBooks = _context.BooksAuthorsLinks.AsNoTracking().Where(l => l.OwnerId == Author.OwnerId && l.AuthorId == Author.AuthorId).Count();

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
                if (exInner.Number == 2627)
                {
                    ModelState.AddModelError("Author.AuthorName", "Author already exists");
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

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = DataItems.Author, Action = DataActions.Updated, Id = Author.AuthorId, Owner = Author.OwnerId, Message = Author.AuthorName });
    }

    public List<ErrorType> HandleAuthorConcurrency(EntityEntry entry)
    {
        List<ErrorType> errors = null;

        var author = entry.Entity as Author ?? throw new NotSupportedException("Don't know how to handle concurrency conflicts for " +
            entry.Metadata.Name);

        var whatTheDatabaseHasNow =
             _context.Set<Author>().AsNoTracking()
             .Where(p => p.AuthorId == author.AuthorId && p.OwnerId == author.OwnerId)
             .SingleOrDefault();
        if (whatTheDatabaseHasNow == null)
        {
            return errors;
        }

        errors = [];

        var otherUserData =
            _context.Entry(whatTheDatabaseHasNow);

        foreach (var property in entry.Metadata.GetProperties())
        {
            var theOriginalValue = entry
                .Property(property.Name).OriginalValue;
            var otherUserValue = otherUserData
                .Property(property.Name).CurrentValue;
            var whatIWantedItToBe = entry
                .Property(property.Name).CurrentValue;

            // Logic to decide which value should be written to database
            if (property.Name == nameof(author.ChangeCheck))
            {
                entry.Property(property.Name).CurrentValue = otherUserValue;
                entry.Property(property.Name).OriginalValue = otherUserValue;
            }
            else
            {
                if ((whatIWantedItToBe != null && otherUserValue != null) &&
                    !whatIWantedItToBe.Equals(otherUserValue))
                {
                    errors.Add(new(property.Name, $"updated to: {otherUserValue}"));
                }
                else if ((whatIWantedItToBe == null && otherUserValue != null) ||
                    (whatIWantedItToBe != null && otherUserValue == null))
                {
                    errors.Add(new(property.Name, $"updated to: {otherUserValue}"));
                }
            }
            //entry.Property(property.Name).OriginalValue =
            //    otherUserData.Property(property.Name)
            //        .CurrentValue;
        }

        return errors;
    }

}


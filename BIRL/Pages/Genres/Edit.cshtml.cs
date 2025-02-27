using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Text.Json;

namespace BIRL.Pages.Genres;

public class EditModel : BasePageModel
{
    public EditModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, ILogger<EditModel> logger)
        : base(context, configuration, authorizationService, logger) { }

    [BindProperty(SupportsGet = true)]
    public Genre genre { get; set; }

    [BindProperty]
    public string ChangeCheckStr { get; set; }

    public async Task<IActionResult> OnGetAsync(int Genreid, string OwnerId)
    {
        _logger.LogInformation("Edit Genre id={id}, owner={owner}", Genreid, OwnerId);

        if (Genreid == 0 || string.IsNullOrEmpty(OwnerId))
        {
            ShowError("No genreid or OwnerId name passed");
            return Page();
        }

        if ((genre = await _context.Genres.FindAsync(Genreid, OwnerId)) is null)
        {
            ShowError($"Genre with id: {Genreid} was deleted by another process.");
            return Page();
        }

        var isAuthorized = await _authorizationService.AuthorizeAsync(
                                        User, genre,
                                        BIRLOperations.Update);
        if (!isAuthorized.Succeeded)
        {
            return StatusCode(StatusCodes.Status403Forbidden);
        }

        ChangeCheckStr = JsonSerializer.Serialize(genre.ChangeCheck);

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        genre.ChangeCheck = JsonSerializer.Deserialize<byte[]>(ChangeCheckStr);

        genre.Moddate = DateTime.Now;

        try
        {
            _context.Attach(genre).State = EntityState.Modified;

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            var entry = ex.Entries.Single();
            var errors = HandleGenreConcurrency(entry);
            var genre = entry.Entity as Genre;

            ChangeCheckStr = JsonSerializer.Serialize(genre.ChangeCheck);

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
                    ModelState.AddModelError($"genre.{error.property}", error.error);
                }

                return Page();
            }

            _logger.LogError(BIRLEventId.DbUpdateConcurrencyException, "Concurrency error while attempting to save Genre id: {id} ownerid: {owner}", genre.GenreId, genre.OwnerId);

        }
        catch (DbUpdateException ex)
        {
            if (ex.GetBaseException() is SqlException exInner)
            {
                if (exInner.Number == 2627)
                {
                    ModelState.AddModelError("genre.GenreName", "Genre already exists");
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

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = DataItems.Genre, Action = DataActions.Updated, Id = genre.GenreId, Owner = genre.OwnerId, Message = genre.GenreName });
    }
    public List<ErrorType> HandleGenreConcurrency(EntityEntry entry)
    {
        List<ErrorType> errors = null;

        var genre = entry.Entity as Genre ?? throw new NotSupportedException("Don't know how to handle concurrency conflicts for " +
            entry.Metadata.Name);

        var whatTheDatabaseHasNow =
             _context.Set<Genre>().AsNoTracking()
             .Where(p => p.GenreId == genre.GenreId && p.OwnerId == genre.OwnerId)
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
            if (property.Name == nameof(genre.ChangeCheck))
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

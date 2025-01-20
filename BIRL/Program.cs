global using BIRL.Authorization;
global using BIRL.Logger;
global using BIRL.Models;
global using BIRL_Lib;
global using Microsoft.AspNetCore.Identity;
global using Microsoft.AspNetCore.Mvc.RazorPages;
global using Microsoft.EntityFrameworkCore;
using BIRL;
using BIRL.Pages.Books;
using IdentitySample.Logger;
using Microsoft.Extensions.Logging.EventLog;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("SQLContext");

builder.Services.AddDbContext<BIRLContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDbContext<LogContext>(options =>
    options.UseSqlServer(connectionString));

builder.Logging.ClearProviders();

builder.Logging.AddDebug();

builder.Logging.AddColorConsoleLogger();

//builder.Logging.AddColorConsoleLogger(configuration =>
//{
//    // Replace warning value from appsettings.json of "Cyan"
//    configuration.LogLevelToColorMap[LogLevel.Warning] = ConsoleColor.DarkYellow;
//    // Replace warning value from appsettings.json of "Red"
//    configuration.LogLevelToColorMap[LogLevel.Error] = ConsoleColor.DarkRed;
//});

builder.Logging.AddDBLogger(options =>
        options.ConnectionString = connectionString
);

builder.Logging.AddEventLog(new EventLogSettings()
{
    SourceName = "BIRL_Sql",
    LogName = "BIRL_SQLServer"
}
);

var appSettings = builder.Configuration.GetSection("AppSettings").Get<AppSettings>();

builder.Services.AddSingleton<IBookService>(o =>
    new BookService(appSettings.Google.ApplicationName, appSettings.Google.APIKey));

builder.Services.AddScoped<IOptionsValues, OptionsValues>();

#if DEBUG
builder.Services.AddDatabaseDeveloperPageExceptionFilter();
#else
        // The default HSTS value is 30 days. See https://aka.ms/aspnetcore-hsts.
        builder.Services.AddHsts(options =>
        {
            options.Preload = true;
            options.IncludeSubDomains = true;
            options.MaxAge = TimeSpan.FromDays(730);
        }
       );
#endif

builder.Services.AddRazorPages();

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var services = scope.ServiceProvider;

    try
    {
        BIRLRoles.Initialize(services, "BIRLAdminchangeme2!").Wait();

        SeedData.Initialize(services).Wait();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Database error: {Message}", ex.Message);
    }

}


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Errors/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseStatusCodePagesWithReExecute("/Errors/{0}");

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

//MinimalAPIs here

#region APIs
//Called from _BaseBooksPageScriptsPartial during Author assignment
app.MapPost("/api/books/addauthor", ([FromBody] BaseBooksPageModel.JsonAssignedAuthors model, BIRLContext context) =>
{
    string jsonAssignedAuthors = string.Empty;

    var AssignedAuthors = string.IsNullOrEmpty(model.jsonAssignedAuthors) ? [] : JsonSerializer.Deserialize<List<Authors>>(model.jsonAssignedAuthors);

    if (context.Authors.Find(model.id, model.DataOwner) is Author theAuthor)
    {
        AssignedAuthors.Add(new() { Id = theAuthor.AuthorId, Name = theAuthor.AuthorName, OwnerId = theAuthor.OwnerId });

        AssignedAuthors.Sort((a, b) => a.Name.CompareTo(b.Name));

        jsonAssignedAuthors = JsonSerializer.Serialize(AssignedAuthors);
    }

    return Results.Ok(jsonAssignedAuthors);
});

//Called from _BaseBooksPageScriptsPartial during Author unassignment
app.MapPost("/api/books/removeauthor", ([FromBody] BaseBooksPageModel.JsonAssignedAuthors model) =>
{
    string jsonAssignedAuthors = string.Empty;

    var AssignedAuthors = string.IsNullOrEmpty(model.jsonAssignedAuthors) ? [] : JsonSerializer.Deserialize<List<Authors>>(model.jsonAssignedAuthors);

    AssignedAuthors.Remove(AssignedAuthors.Find(a => a.Id.Equals(model.id)));

    jsonAssignedAuthors = JsonSerializer.Serialize(AssignedAuthors);

    return Results.Ok(jsonAssignedAuthors);
});

//Called from _BaseBooksPageScriptsPartial during Author refresh
app.MapPost("/api/books/refreshauthors", ([FromBody] BaseBooksPageModel.JsonAssignedAuthors model, BIRLContext context) =>
{
    string jsonAssignedAuthors = string.Empty;

    var AssignedAuthors = string.IsNullOrEmpty(model.jsonAssignedAuthors) ? [] : JsonSerializer.Deserialize<List<Authors>>(model.jsonAssignedAuthors);

    for (int i = 0; i < AssignedAuthors.Count; i++)
    {
        if (context.Authors.Find(AssignedAuthors[i].Id, AssignedAuthors[i].OwnerId) is Author refAuthor)
        {
            AssignedAuthors[i].Name = refAuthor.AuthorName;
        }
        else
        {
            AssignedAuthors.RemoveAt(i);
        }
    }

    jsonAssignedAuthors = JsonSerializer.Serialize(AssignedAuthors);

    return Results.Ok(jsonAssignedAuthors);
});

//Called from _BaseBooksPageScriptsPartial to get last name of first author
app.MapPost("/api/books/authorlastname", ([FromBody] BaseBooksPageModel.JsonAssignedAuthors model) =>
{
    string lastName = string.Empty;
    var AssignedAuthors = string.IsNullOrEmpty(model.jsonAssignedAuthors) ? [] : JsonSerializer.Deserialize<List<Authors>>(model.jsonAssignedAuthors);

    if (AssignedAuthors is not null && AssignedAuthors.Count > 0)
    {
        int comma = AssignedAuthors[0].Name.IndexOf(',');
        lastName = comma != -1 ? AssignedAuthors[0].Name[..comma] : AssignedAuthors[0].Name;
    }

    return Results.Text(lastName);
});

//Called from _BaseBooksPageScriptsPartial during List assignment
app.MapPost("/api/books/addlist", ([FromBody] BaseBooksPageModel.JsonAssignedLists model, BIRLContext context) =>
{
    string jsonAssignedLists = string.Empty;

    var AssignedLists = string.IsNullOrEmpty(model.jsonAssignedLists) ? [] : JsonSerializer.Deserialize<List<Booklist>>(model.jsonAssignedLists);

    if (context.Lists.Find(model.id, model.DataOwner) is List theList)
    {
        AssignedLists.Add(new(theList, null, true, true));

        AssignedLists.Sort((a, b) => a.ListName.CompareTo(b.ListName));

        jsonAssignedLists = JsonSerializer.Serialize(AssignedLists);
    }

    return Results.Ok(jsonAssignedLists);
});

//Called from _BaseBooksPageScriptsPartial during List unassignment
app.MapPost("/api/books/removelist", ([FromBody] BaseBooksPageModel.JsonAssignedLists model) =>
{
    string jsonAssignedLists = string.Empty;

    var AssignedLists = string.IsNullOrEmpty(model.jsonAssignedLists) ? [] : JsonSerializer.Deserialize<List<Booklist>>(model.jsonAssignedLists);

    AssignedLists.Remove(AssignedLists.Find(l => l.Listid.Equals(model.id)));

    jsonAssignedLists = JsonSerializer.Serialize(AssignedLists);

    return Results.Ok(jsonAssignedLists);
});

//Called from _BaseBooksPageScriptsPartial during List rank change
app.MapPost("/api/books/rankchanged", ([FromBody] BaseBooksPageModel.JsonAssignedLists model) =>
{
    string jsonAssignedLists = string.Empty;

    var AssignedLists = string.IsNullOrEmpty(model.jsonAssignedLists) ? [] : JsonSerializer.Deserialize<List<Booklist>>(model.jsonAssignedLists);

    if (AssignedLists.Find(l => l.Listid == model.id) is Booklist theList)
    {
        theList.Rank = model.rank == 0 ? null : model.rank;
        theList.FocusMe = false;
        jsonAssignedLists = JsonSerializer.Serialize(AssignedLists);
    }

    return Results.Ok(jsonAssignedLists);
});

//Called from _BaseBooksPageScriptsPartial during Lists refresh
app.MapPost("/api/books/refreshlists", ([FromBody] BaseBooksPageModel.JsonAssignedLists model, BIRLContext context) =>
{
    string jsonAssignedLists = string.Empty;

    var AssignedLists = string.IsNullOrEmpty(model.jsonAssignedLists) ? [] : JsonSerializer.Deserialize<List<Booklist>>(model.jsonAssignedLists);

    for (int i = 0; i < AssignedLists.Count; i++)
    {
        if (context.Lists.Find(AssignedLists[i].Listid, AssignedLists[i].Ownerid) is List refList)
        {
            AssignedLists[i].ListName = refList.ListName;
            AssignedLists[i].Description = refList.Description;
        }
        else
        {
            AssignedLists.RemoveAt(i);
        }
    }

    jsonAssignedLists = JsonSerializer.Serialize(AssignedLists);

    return Results.Ok(jsonAssignedLists);
});

//Called from _BaseBooksPageScriptsPartial during Genre assignment
app.MapPost("/api/books/addgenre", ([FromBody] BaseBooksPageModel.JsonAssignedGenres model, BIRLContext context) =>
{
    string jsonAssignedGenres = string.Empty;

    var AssignedGenres = string.IsNullOrEmpty(model.jsonAssignedGenres) ? [] : JsonSerializer.Deserialize<List<Genre>>(model.jsonAssignedGenres);

    if (context.Genres.Find(model.id, model.DataOwner) is Genre theGenre)
    {
        AssignedGenres.Add(theGenre);

        AssignedGenres.Sort((a, b) => a.GenreName.CompareTo(b.GenreName));

        jsonAssignedGenres = JsonSerializer.Serialize(AssignedGenres);
    }

    return Results.Ok(jsonAssignedGenres);
});

//Called from _BaseBooksPageScriptsPartial during Genre unassignment
app.MapPost("/api/books/removegenre", ([FromBody] BaseBooksPageModel.JsonAssignedGenres model) =>
{
    string jsonAssignedGenres = string.Empty;

    var AssignedGenres = string.IsNullOrEmpty(model.jsonAssignedGenres) ? [] : JsonSerializer.Deserialize<List<Genre>>(model.jsonAssignedGenres);

    AssignedGenres.Remove(AssignedGenres.Find(g => g.GenreId.Equals(model.id)));

    jsonAssignedGenres = JsonSerializer.Serialize(AssignedGenres);

    return Results.Ok(jsonAssignedGenres);
});

//Called from _BaseBooksPageScriptsPartial during Genre refresh
app.MapPost("/api/books/refreshgenres", ([FromBody] BaseBooksPageModel.JsonAssignedGenres model, BIRLContext context) =>
{
    string jsonAssignedGenres = string.Empty;

    var AssignedGenres = string.IsNullOrEmpty(model.jsonAssignedGenres) ? [] : JsonSerializer.Deserialize<List<Genre>>(model.jsonAssignedGenres);

    for (int i = 0; i < AssignedGenres.Count; i++)
    {
        if (context.Genres.Find(AssignedGenres[i].GenreId, AssignedGenres[i].OwnerId) is Genre refGenre)
        {
            AssignedGenres[i].GenreName = refGenre.GenreName;
        }
        else
        {
            AssignedGenres.RemoveAt(i);
        }
    }

    jsonAssignedGenres = JsonSerializer.Serialize(AssignedGenres);

    return Results.Ok(jsonAssignedGenres);
});

//Called from Authors/Index.cshtml to update the number of books for each author
app.MapPost("/api/authors/updatebooks/{AuthorId}/{Ownerid}", (int AuthorId, string Ownerid, BIRLContext context) =>
{
    int NumBooks = context.BooksAuthorsLinks.Where(a => a.OwnerId == Ownerid && a.AuthorId == AuthorId).Count();

    return Results.Text(NumBooks.ToString());
});

//Called from Booklists/Index.cshtml to update the number of books for each list
app.MapPost("/api/lists/updatebooks/{ListId}/{Ownerid}", (int ListId, string Ownerid, BIRLContext context) =>
{
    int NumBooks = context.BooksListsLinks.Where(l => l.OwnerId == Ownerid && l.ListId == ListId).Count();

    return Results.Text(NumBooks.ToString());
});

//Called from Genres/Index.cshtml to update the number of books for each genre
app.MapPost("/api/genres/updatebooks/{GenreId}/{Ownerid}", (int GenreId, string Ownerid, BIRLContext context) =>
{
    int NumBooks = context.BooksGenreLinks.Where(g => g.OwnerId == Ownerid && g.GenreId == GenreId).Count();

    return Results.Text(NumBooks.ToString());
});

//Called from Books/Index.cshtml to get name of the author
app.MapPost("/api/books/authorname/{Id}/{OwnerId}", (int Id, string OwnerId, BIRLContext context) =>
{
    var author = context.Authors.Find(Id, OwnerId);

    return Results.Text(author?.AuthorName);
});

//Called from Books/Index.cshtml to get name of genre
app.MapPost("/api/books/genrename/{Id}/{OwnerId}", (int Id, string OwnerId, BIRLContext context) =>
{
    var genre = context.Genres.Find(Id, OwnerId);

    return Results.Text(genre?.GenreName);
});

#endregion

//app.MapStaticAssets();
app.MapRazorPages();
//.WithStaticAssets();
app.MapControllers();

app.Run();


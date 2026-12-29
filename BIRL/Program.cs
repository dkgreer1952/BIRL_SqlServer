global using BIRL.Authorization;
global using BIRL.Logger;
global using BIRL.Models;
global using BIRL_Lib;
global using Microsoft.AspNetCore.Identity;
global using Microsoft.AspNetCore.Mvc.RazorPages;
global using Microsoft.EntityFrameworkCore;
using BIRL;
using BIRL.Pages.Authors;
using BIRL.Pages.Booklists;
using BIRL.Pages.Books;
using BIRL.Pages.Genres;
using IdentitySample.Logger;

#if COMPRESSION
using Microsoft.AspNetCore.ResponseCompression;
using System.IO.Compression;
#endif
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging.EventLog;
using Scalar.AspNetCore;
using System.Globalization;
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

/*
   Optional color overrides of appsettings.Staging.json for specific log levels.
    builder.Logging.AddColorConsoleLogger(configuration =>
    {
    configuration.LogLevelToColorMap[LogLevel.Warning] = ConsoleColor.DarkYellow;
    configuration.LogLevelToColorMap[LogLevel.Error] = ConsoleColor.DarkRed;
    });
 */

/* 
  Note: The ColorConsoleLogger is only visible when executing with a launch profile having "commandName": "Project", e.g.:

    "Staging": {
      "commandName": "Project",
      "launchBrowser": true,
      "hotReloadEnabled": false,
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Staging"
      },
      "dotnetRunMessages": true,
      "applicationUrl": "https://localhost:44317;http://localhost:5118"
    }

  This profile will look for appsettings.Staging.json, which contains the section:

  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "System": "Information",
      "Microsoft": "Information",
      "Microsoft.Hosting.Lifetime": "Information"
    },
    "EventLog": {
      "LogLevel": {
        "Default": "None"
      }
    },
    "ColorConsole": {
      "LogLevel": {
        "Default": "Information",
        "Microsoft.AspNetCore": "Error",
        "Microsoft.EntityFrameworkCore": "Information",
        "Microsoft.WebTools": "Information",
        "Microsoft.EntityFrameworkCore.Model.Validation": "Error"
      },
      "LogLevelToColorMap": {
        "Trace": "Cyan",
        "Debug": "Blue",
        "Information": "DarkGreen",
        "Warning": "Yellow",
        "Error": "Red",
        "Critical": "Magenta"
      }
    }
  },
 */

builder.Logging.AddDBLogger(options =>
        options.ConnectionString = connectionString
);
#if COMPRESSION
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<BrotliCompressionProvider>(); //Priortize Brotli for modern browsers...
    options.Providers.Add<GzipCompressionProvider>(); //...then Gzip for older browsers
    options.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat([
        "application/json",
        "application/api+json",
        "text/csv",
        "text/javascript",
        "image/svg+xml",
        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        "application/xhtml+xml"
    ]);
});

builder.Services.Configure<BrotliCompressionProviderOptions>(options =>
{
    options.Level = CompressionLevel.Fastest;
});

builder.Services.Configure<GzipCompressionProviderOptions>(options =>
{
    options.Level = CompressionLevel.SmallestSize;
});
#endif
if (OperatingSystem.IsWindows()) //Runtime OS detection
{
    builder.Logging.AddEventLog(new EventLogSettings()
    {
        SourceName = "BIRL_Sql",
        LogName = "BIRL_SQLServer"
    });
}

var appSettings = builder.Configuration.GetSection("AppSettings").Get<AppSettings>();

builder.Services.AddScoped<IOptionsValues, OptionsJson>(); //Provides read/write access to the configuration options for each user.
builder.Services.AddSingleton<IAPIService, APIService>(); //Provides mapping of Minimal API names to urls for use in Javascript clients.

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

builder.Services.AddRazorPages(options =>
{
    options.Conventions.AllowAnonymousToPage("/DatabaseDown");

})
    .AddViewOptions(options =>
    {
        options.HtmlHelperOptions.ClientValidationEnabled = false;
    });

builder.Services.AddOpenApi();
builder.Services.AddValidation();

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var services = scope.ServiceProvider;

    try
    {
        using var context = services.GetRequiredService<BIRLContext>();

        if (context.Database.CanConnect())
        {
            BIRLRoles.Initialize(services, "BIRLAdminchangeme2!").Wait();

            SeedData.Initialize(services).Wait();
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Database error: {Message}", ex.Message);
    }

}

// Set global culture and date format
var cultureInfo = new CultureInfo("en-US")
{
    DateTimeFormat =
    {
        ShortDatePattern = appSettings.ShortDatePattern,
        LongDatePattern = appSettings.LongDatePattern
    }
};

// Apply culture globally
CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;

app.MapOpenApi(); //Needed to dynamically map Minimal API names to urls in Javascript clients.

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseMigrationsEndPoint();

    //Scalar UI is only enabled in development to avoid exposing sensitive information in production.
    app.MapScalarApiReference(options =>
    {
        options.ShowOperationId<ScalarOptions>();
    });
}
else
{
    app.UseExceptionHandler("/Errors/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
    app.UseHttpsRedirection();
}

#if COMPRESSION
app.UseResponseCompression(); //Do  this first...
#endif
app.UseStaticFiles(); //then this

app.UseStatusCodePagesWithReExecute("/Errors/{0}");

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

#region MinimalAPIs

var apiGrp = app.MapGroup("/api").WithTags("BIRL");
var bookGrp = apiGrp.MapGroup("/books").WithTags("Books");
var authorGrp = apiGrp.MapGroup("/authors").WithTags("Authors");
var listGrp = apiGrp.MapGroup("/lists").WithTags("Lists");
var genreGrp = apiGrp.MapGroup("/genres").WithTags("Genres");
var configGrp = apiGrp.MapGroup("/config").WithTags("Config");

//Note: The [From*] attributes below may be omitted.  The Razor framework will search for the sources.
//Adding the attributes explicitly improves efficiency.

//Called from books_index.ts when a book is added or updated to update the column header counts on the Books page
//if this option is on
bookGrp.MapPost("/columncounts/{jsonParams}", (string jsonParams, [FromBody] string sql, [FromServices] BIRLContext context) =>
{
    BirlParam[] birlParams = JsonSerializer.Deserialize<BirlParam[]>(jsonParams);

    //Because SqlParameter cannot be safely serialized, re-construct a local array from birlParams and pass it to FromSqlRaw

    SqlParameter[] sqlParams = Array.ConvertAll(birlParams, element =>
    {
        return element.pType switch
        {
            ParamType.Int32 => new SqlParameter(element.pName, element.iValue),
            ParamType.String => new SqlParameter(element.pName, element.sValue),
            _ => null
        };
    });

    var qryBooks = context.BirlTitlesAndAuthors.FromSqlRaw(sql, sqlParams);

    var books = qryBooks.AsNoTracking().Select(b => new
    {
        b.BookId,
        b.OwnerId,
        b.Hardcover,
        b.Paperback,
        b.Kindle,
        b.Nook,
        b.Acquired,
        b.Read
    }).ToArray();

    ColumnCounts columnCounts = new()
    {
        ShowColumnCounts = true,

        NumHardcover = books.Count(b => b.Hardcover != null),
        NumPaperback = books.Count(b => b.Paperback != null),
        NumKindle = books.Count(b => b.Kindle != null),
        NumNook = books.Count(b => b.Nook != null),
        NumAcquired = books.Count(b => b.Acquired != null),
        NumRead = books.Count(b => b.Read != null)
    };

    return Results.Ok(columnCounts);
})
.WithName("ColumnCounts")
.WithSummary("Gets the column header counts for display on the Books page");

//Called from books_index.ts when a book is added or updated to determine whether the book should be displayed (i.e. is not filtered out) on the Books page
bookGrp.MapPost("/isbookvisible/{id:min(1)}/{jsonParams}", (int id, string jsonParams, [FromBody] string sql, [FromServices] BIRLContext context) =>
{
    BirlParam[] birlParams = JsonSerializer.Deserialize<BirlParam[]>(jsonParams);

    //Because SqlParameter cannot be safely serialized, re-construct a local array from birlParams and pass it to FromSqlRaw

    SqlParameter[] sqlParams = Array.ConvertAll(birlParams, element =>
    {
        return element.pType switch
        {
            ParamType.Int32 => new SqlParameter(element.pName, element.iValue),
            ParamType.String => new SqlParameter(element.pName, element.sValue),
            _ => null
        };
    });

    var qryBooks = context.BirlTitlesAndAuthors.FromSqlRaw(sql, sqlParams);
    var IsVisible = qryBooks.AsNoTracking().Any(b => b.BookId == id);

    return Results.Ok(IsVisible);
})
.WithName("IsBookVisible")
.WithSummary("Determines whether a book should be displayed on the Books page");

//Called from books_addedit.ts during Author assignment
bookGrp.MapPut("/addauthor/{id:min(1)}/{DataOwner}", (int id, string DataOwner, [FromBody] List<Authors> AssignedAuthors, [FromServices] BIRLContext context) =>
{
    AssignedAuthors ??= [];

    if (context.Authors.Find(id, DataOwner) is Author theAuthor)
    {
        AssignedAuthors.Add(new(theAuthor));

        AssignedAuthors.Sort((a, b) =>
        {
            var ret = String.Compare(a.Role, b.Role);
            if (ret == 0) ret = a.Name.CompareTo(b.Name);
            return ret;
        });
    }

    return Results.Ok(AssignedAuthors);
})
.WithName("AddAuthor")
.WithSummary("Adds an author to the assigned authors list");

//Called from books_addedit.ts during Author unassignment
bookGrp.MapDelete("/removeauthor/{id:min(1)}/{DataOwner}", (int id, string DataOwner, [FromBody] List<Authors> AssignedAuthors) =>
{
    AssignedAuthors.Remove(AssignedAuthors.Find(a => a.Id == id && a.OwnerId == DataOwner));

    return Results.Ok(AssignedAuthors);
})
.WithName("RemoveAuthor")
.WithSummary("Removes an author from the assigned authors list");

//Called from books_addedit.ts during Author refresh
bookGrp.MapPost("/refreshassignedauthors", ([FromBody] List<Authors> AssignedAuthors, [FromServices] BIRLContext context) =>
{
    AssignedAuthors ??= [];

    for (int i = AssignedAuthors.Count-1; i >= 0; i--)
    {
        if (context.Authors.AsNoTracking().FirstOrDefault(a => a.AuthorId == AssignedAuthors[i].Id && a.OwnerId == AssignedAuthors[i].OwnerId) is Author refAuthor)
        {
            AssignedAuthors[i].Name = refAuthor.AuthorName;
            AssignedAuthors[i].Role = refAuthor.Role;
        }
        else
        {
            AssignedAuthors.RemoveAt(i);
        }
    }

    AssignedAuthors.Sort((a, b) =>
    {
        var ret = String.Compare(a.Role, b.Role);
        if (ret == 0) ret = a.Name.CompareTo(b.Name);
        return ret;
    });

    return Results.Ok(AssignedAuthors);
})
.WithName("RefreshAssignedAuthors")
.WithSummary("Refreshes the assigned authors list from the database");

//Called from books_addedit.ts during List assignment
bookGrp.MapPut("/addlist/{id:min(1)}/{DataOwner}", (int id, string DataOwner, [FromBody] List<Booklist> AssignedLists, [FromServices] BIRLContext context) =>
{
    AssignedLists ??= [];

    if (context.Lists.AsNoTracking().FirstOrDefault(l => l.ListId == id && l.OwnerId == DataOwner) is List theList)
    {
        AssignedLists.Add(new(theList, null, null, true));

        AssignedLists.Sort((a, b) => a.ListName.CompareTo(b.ListName));
    }

    return Results.Ok(AssignedLists);
})
.WithName("AddList")
.WithSummary("Adds a list to the assigned lists");

//Called from books_addedit.ts during List unassignment
bookGrp.MapDelete("/removelist/{id:min(1)}/{DataOwner}", (int id, string DataOwner, [FromBody] List<Booklist> AssignedLists) =>
{
    AssignedLists.Remove(AssignedLists.Find(l => l.Listid.Equals(id) && l.Ownerid.Equals(DataOwner)));

    return Results.Ok(AssignedLists);
})
.WithName("RemoveList")
.WithSummary("Removes a list from the assigned lists");

//Called from books_addedit.ts during List rank change
//Note: min(1) constraint on rank route parameter is a backstop to, and should match, min="1" constraint on the input in _AssignedListsPartial.cshtml
bookGrp.MapPut("/rankchanged/{id:min(1)}/{Ownerid}/{rank:min(1)?}", (int id, string Ownerid, int? rank, [FromBody] List<Booklist> AssignedLists) =>
{
    if (AssignedLists.Find(l => l.Listid == id && l.Ownerid == Ownerid) is Booklist theList)
    {
        theList.Rank = rank;
    }

    return Results.Ok(AssignedLists);
})
.WithName("RankChanged")
.WithSummary("Changes the rank of a list in the assigned lists");

//Called from books_addedit.ts during Lists refresh
bookGrp.MapPost("/refreshlists", ([FromBody] List<Booklist> AssignedLists, [FromServices] BIRLContext context) =>
{
    AssignedLists ??= [];

    for (int i = AssignedLists.Count-1; i >= 0; i--)
    {
        if (context.Lists.AsNoTracking().FirstOrDefault(l => l.ListId == AssignedLists[i].Listid && l.OwnerId == AssignedLists[i].Ownerid) is List refList)
        {
            AssignedLists[i].ListName = refList.ListName;
            AssignedLists[i].Description = refList.Description;
        }
        else
        {
            AssignedLists.RemoveAt(i);
        }
    }

    AssignedLists.Sort((a, b) => a.ListName.CompareTo(b.ListName));

    return Results.Ok(AssignedLists);
})
.WithName("RefreshAssignedLists")
.WithSummary("Refreshes the assigned lists from the database");

//Called from books_addedit.ts during Genre assignment
bookGrp.MapPut("/addgenre/{id:min(1)}/{DataOwner}", (int id, string DataOwner, [FromBody] List<Genre> AssignedGenres, [FromServices] BIRLContext context) =>
{
    AssignedGenres ??= [];

    if (context.Genres.Find(id, DataOwner) is Genre theGenre)
    {
        AssignedGenres.Add(theGenre);

        AssignedGenres.Sort((a, b) => a.GenreName.CompareTo(b.GenreName));
    }

    return Results.Ok(AssignedGenres);
})
.WithName("AddGenre")
.WithSummary("Adds a genre to the assigned genres list");

//Called from books_addedit.ts during Genre unassignment
bookGrp.MapDelete("/removegenre/{id:min(1)}/{DataOwner}", (int id, string DataOwner, [FromBody] List<Genre> AssignedGenres) =>
{
    AssignedGenres.Remove(AssignedGenres.Find(g => g.GenreId.Equals(id) && g.OwnerId.Equals(DataOwner)));

    return Results.Ok(AssignedGenres);
})
.WithName("RemoveGenre")
.WithSummary("Removes a genre from the assigned genres list");

//Called from books_index.ts during Genre refresh
bookGrp.MapPost("/refreshgenres", ([FromBody] List<Genre> AssignedGenres, [FromServices] BIRLContext context) =>
{
    AssignedGenres ??= [];

    for (int i = AssignedGenres.Count-1; i >= 0; i--)
    {
        if (context.Genres.AsNoTracking().FirstOrDefault(g => g.GenreId == AssignedGenres[i].GenreId && g.OwnerId == AssignedGenres[i].OwnerId) is Genre refGenre)
        {
            AssignedGenres[i].GenreName = refGenre.GenreName;
        }
        else
        {
            AssignedGenres.RemoveAt(i);
        }
    }

    AssignedGenres.Sort((a, b) => a.GenreName.CompareTo(b.GenreName));

    return Results.Ok(AssignedGenres);
})
.WithName("RefreshAssignedGenres")
.WithSummary("Refreshes the assigned genres list from the database");

//Called from books_addedit.ts LoadUnassignedAuthors function
bookGrp.MapPost("/unassignedauthors/{OwnerId}/{AuthorPattern}", (string OwnerId, string AuthorPattern, [FromBody] Authors[] AssignedAuthors, [FromServices] BIRLContext context) =>
{
    var decodedPattern = Uri.UnescapeDataString(AuthorPattern);

    List<int> assignedAuthorIds = AssignedAuthors != null ? [.. AssignedAuthors.Select(a => a.Id)] : [];

    // Refresh authors dropist
    var qryUnassignedAuthors = from a in context.Authors.AsNoTracking()
                               where a.OwnerId.Equals(OwnerId)
                               orderby a.AuthorName
                               select new Authors { Id = a.AuthorId, Name = a.AuthorName };

    if (decodedPattern != "*") // "*" passed from LoadUnassignedAuthors indicates no pattern
    {
        qryUnassignedAuthors = qryUnassignedAuthors.Where(a => a.Name.Contains(decodedPattern));
    }

    if (assignedAuthorIds.Count > 0)
    {
        qryUnassignedAuthors = qryUnassignedAuthors.Where(a => !assignedAuthorIds.Contains(a.Id));
    }

    Authors[] UnassignedAuthors = [.. qryUnassignedAuthors];

    return Results.Ok(UnassignedAuthors);
})
.WithName("UnassignedAuthors")
.WithSummary("Gets the unassigned authors for the specified owner and pattern");

//Called from books_addedit.ts LoadUnassignedLists function
bookGrp.MapPost("/unassignedlists/{OwnerId}", (string OwnerId, [FromBody] Booklist[] AssignedLists, [FromServices] BIRLContext context) =>
{
    List<int> assignedListIds = AssignedLists != null ? [.. AssignedLists.Select(l => l.Listid)] : [];

    IQueryable<Booklist> qryUnassignedLists = from l in context.Lists.AsNoTracking()
                                          where l.OwnerId.Equals(OwnerId)
                                          orderby l.ListName
                                          select new Booklist { Listid = l.ListId, ListName = l.ListName };

    if (assignedListIds.Count > 0)
    {
        qryUnassignedLists = qryUnassignedLists.Where(l => !assignedListIds.Contains(l.Listid));
    }

    Booklist[] UnassignedLists = [.. qryUnassignedLists];

    return Results.Ok(UnassignedLists);
})
.WithName("UnassignedLists")
.WithSummary("Gets the unassigned lists for the specified owner");

//Called from books_addedit.ts LoadUnassignedGenres function
bookGrp.MapPost("/unassignedgenres/{OwnerId}", (string OwnerId, [FromBody] Genre[] AssignedGenres, [FromServices] BIRLContext context) =>
{
    List<int> assignedGenreIds = AssignedGenres != null ? [.. AssignedGenres.Select(g => g.GenreId)] : [];

    //Refresh Genres droplist

    IQueryable<Genre> qryUnassignedGenres = from g in context.Genres.AsNoTracking()
                                            where g.OwnerId.Equals(OwnerId)
                                            orderby g.GenreName
                                            select g;

    if (assignedGenreIds.Count > 0)
    {
        qryUnassignedGenres = qryUnassignedGenres.Where(g => !assignedGenreIds.ToList().Contains(g.GenreId));
    }

    Genre[] UnassignedGenres = [.. qryUnassignedGenres];

    return Results.Ok(UnassignedGenres);
})
.WithName("UnassignedGenres")
.WithSummary("Gets the unassigned genres for the specified owner");

//Called from books_addedit.ts to obtain the base64 string representing an image
bookGrp.MapPost("/imagebase64", async ([FromBody] BookCoverModel image) =>
{
    try
    {
        var imageBytes = await BaseBooksPageModel.GetImageBytesAsync(image.imageUrl);
        return Results.Text(Convert.ToBase64String(imageBytes));
    }
    catch (Exception ex)
    {
        return Results.Problem($"Exception:{ex.Message}\nDetails: {ex.InnerException?.Message}");
    }
})
.WithName("ImageBase64")
.WithSummary("Gets the base64 string representing an image");

//Called from books_index.ts to save a newly selected filter
bookGrp.MapPut("/selectfilter/{GroupId:min(0)}/{FilterId:min(0)}/{OwnerId?}", (int GroupId, int FilterId, string OwnerId, [FromServices] IOptionsValues options) =>
{
    if (GroupId == 0 && FilterId != 0)
    {
        return Results.Problem("Invalid filter selection: GroupId is 0 but FilterId is not 0", statusCode: 400);
    }

    try
    {
        options.Initialize(OwnerId);

        options.BookFilter = (GroupId, FilterId) == (0, 0) ? null : new(GroupId, FilterId);
    }
    catch (Exception ex)
    {
        return Results.Problem($"Exception:{ex.Message}\nDetails: {ex.InnerException.Message}");
    }

    return Results.NoContent();
})
.WithName("SelectFilter")
.WithSummary("Saves a newly selected filter for the books page");

//Called from Authors/Index.cshtml to update the number of books for each author
authorGrp.MapGet("/authorsnumbooks/{OwnerId}", (string OwnerId, [FromServices] BIRLContext context) =>
{
    IQueryable<AuthorNumBooks> qryAuthors = context.Authors.AsNoTracking().Where(a => a.OwnerId == OwnerId)
        .LeftJoin(context.BooksAuthorsLinks,
        author => new { author.OwnerId, author.AuthorId },
        authorLink => new { authorLink.OwnerId, authorLink.AuthorId },
        (author, authorLink) => new { author, authorLink })
        .GroupBy(x => new { x.author.AuthorId, x.author.OwnerId })
        .Select(a => new
        {
            a.Key.AuthorId,
            a.Key.OwnerId,
            numBooks = a.Count(x => x.authorLink != null)
        })
        .OrderByDescending(a => a.AuthorId)
        .Select(grp => new AuthorNumBooks(grp.AuthorId, grp.numBooks));

    try
    {
        AuthorNumBooks[] result = [.. qryAuthors];
        return Results.Ok(result);

    }
    catch (Exception ex)
    {
        return Results.Problem($"Exception:{ex.Message}\nDetails: {ex.InnerException?.Message}");
    }
})
.WithName("AuthorsNumBooks")
.WithSummary("Gets the number of books for each author");

//Called from Authors/Edit page to update the number of books for the author
authorGrp.MapGet("/getnumbooksforauthor/{AuthorId:min(1)}/{Ownerid}", (int AuthorId, string Ownerid, [FromServices] BIRLContext context) =>
{
    try
    {
        int NumBooks = context.BooksAuthorsLinks.AsNoTracking().Count(a => a.OwnerId == Ownerid && a.AuthorId == AuthorId);

        return Results.Ok(NumBooks);
    }
    catch (Exception ex)
    {
        return Results.Problem($"Exception:{ex.Message}\nDetails: {ex.InnerException?.Message}");
    }
})
.WithName("GetNumBooksForAuthor")
.WithSummary("Gets the number of books for an author");

//Called from Authors Add or Edit page when pasting into the Description field
authorGrp.MapPost("/striprefs", ([FromBody] string instr) =>
{
    return Results.Text(Refs.StripRefs(instr).outstr);
})
.WithName("StripRefs")
.WithSummary("Strips references from the input string");

//Called from books_index.ts and booksandlists.ts to get author record for a given authorid and ownerid
authorGrp.MapGet("/getauthor/{Id:min(1)}/{OwnerId}", (int Id, string OwnerId, [FromServices] BIRLContext context) =>
{
    if (context.Authors.AsNoTracking().FirstOrDefault(a => a.AuthorId == Id && a.OwnerId == OwnerId) is Author author)
    {
        var authorRecord = new AuthorRecord(
            author.AuthorId,
            author.AuthorName,
            author.Aka,
            author.Role,
            author.Born,
            author.Died,
            author.AuthorAndRole
            );

        return Results.Ok(authorRecord);
    }
    else
    {
        return Results.Problem($"Author with Id {Id} and OwnerId {OwnerId} not found.", statusCode: 404);
    }
})
.WithName("GetAuthor")
.WithSummary("Gets an author record");

//Called from authors_index.ts to determine whether an author should be displayed (i.e. is not filtered out) on the Authors page
authorGrp.MapPut("/isauthorvisible/{AuthorId:min(1)}/{OwnerId}/{AuthorFilter:int}", (int AuthorId, string OwnerId, int AuthorFilter, [FromBody] AuthorParams authorParams, [FromServices] BIRLContext context) =>
{
    bool isVisible = false;

    IQueryable<AuthorItem> qry = AuthorsModel.GetQuery(context, OwnerId, authorParams.MinBooks, authorParams.MaxBooks, authorParams.Search, authorParams.SearchIn);

    AuthorItem author = qry.AsNoTracking().FirstOrDefault(a => a.AuthorId == AuthorId);
    if (author != null)
    {
        isVisible = (AuthorFilterType)AuthorFilter switch
        {
            AuthorFilterType.References => !author.Description.IsEmpty() && Refs.RegexReferences().IsMatch(author.Description),
            AuthorFilterType.NoDescription => author.Description.IsEmpty(),
            AuthorFilterType.NoBorn => author.Born.IsEmpty(),
            _ => true
        };
    }

    return Results.Ok(isVisible);
})
.WithName("IsAuthorVisible")
.WithSummary("Determines whether an author should be displayed (i.e. is not filtered out) on the Authors page");

//Called from authors_index.ts to get the list of authorids that are visible (i.e. not filtered out) on the Authors page
authorGrp.MapPut("/allvisibleids/{OwnerId}/{AuthorFilter:int}", (string OwnerId, AuthorFilterType AuthorFilter, [FromBody] AuthorParams authorParams, [FromServices] IOptionsValues options, [FromServices] BIRLContext context) =>
{
    int[] AuthorIds;

    IQueryable<AuthorItem> qry = AuthorsModel.GetQuery(context, OwnerId, authorParams.MinBooks, authorParams.MaxBooks, authorParams.Search, authorParams.SearchIn);
    
    options.Initialize(OwnerId);

    bool IsFiltered = AuthorFilter != AuthorFilterType.All
        || authorParams.MaxBooks.HasValue || authorParams.MinBooks.HasValue ||
        !authorParams.Search.IsEmpty() || !authorParams.SearchIn.IsEmpty();

    if (!IsFiltered && options.MaxAuthors.HasValue)
    {
        qry = qry.Take(options.MaxAuthors.Value);
    }

    if (AuthorFilter == AuthorFilterType.References)
    {
        /*
       * Cannot use regular expressions within a server-side LINQ query,
       * so fetch all records having a Description first and convert to a List,
       * then filter the List using a regular expression.
       */

        AuthorIds = [.. qry.AsNoTracking().Where(a => !string.IsNullOrEmpty(a.Description)).ToList()
                        .FindAll(a => Refs.RegexReferences().IsMatch(a.Description)).Select(a => a.AuthorId)];
    }
    else
    {
        qry = AuthorFilter switch
        {
            AuthorFilterType.NoDescription => qry.Where(a => string.IsNullOrEmpty(a.Description)),
            AuthorFilterType.NoBorn => qry.Where(a => string.IsNullOrEmpty(a.Born)),
            _ => qry
        };

        AuthorIds = [.. qry.AsNoTracking().Select(a => a.AuthorId)];
    }

    return Results.Ok(AuthorIds);
})
.WithName("AllVisibleAuthorIds")
.WithSummary("Gets the list of author IDs that are visible (i.e. not filtered out) on the Authors page"); //.AddEndpointFilter(ValidationHelper.ValidateOwnerId);

//Called from BooksAndLists report when a book list has been updated
listGrp.MapGet("/getlist/{Id:min(1)}/{OwnerId}", (int Id, string OwnerId, [FromServices] BIRLContext context) =>
{
    var list = context.Lists.AsNoTracking().FirstOrDefault(l => l.ListId == Id && l.OwnerId == OwnerId);

    return Results.Ok(list);
})
.WithName("GetList")
.WithSummary("Gets a list record");

//Called from Booklists/Index.cshtml to update the number of books for each list
listGrp.MapGet("/listsnumbooks/{Ownerid}", (string Ownerid, [FromServices] BIRLContext context) =>
{
    IQueryable<ListNumBooks> qryLists = context.Lists.AsNoTracking().Where(l => l.OwnerId == Ownerid)
        .LeftJoin(context.BooksListsLinks,
        list => new { list.OwnerId, list.ListId },
        listLink => new { listLink.OwnerId, listLink.ListId },
        (list, listLink) => new { list, listLink })
        .GroupBy(x => new { x.list.ListId, x.list.OwnerId })
        .Select(l => new
        {
            l.Key.ListId,
            l.Key.OwnerId,
            numBooks = l.Count(x => x.listLink != null)
        })
        .OrderByDescending(l => l.ListId)
        .Select(grp => new ListNumBooks(grp.ListId, grp.numBooks));

    try
    {
        ListNumBooks[] result = [.. qryLists];

        return Results.Ok(result);

    }
    catch (Exception ex)
    {
        return Results.Problem($"Exception:{ex.Message}\nDetails: {ex.InnerException?.Message}");
    }
})
.WithName("ListsNumBooks")
.WithSummary("Gets the number of books for each list");

//Called from booklists_addedit.ts
listGrp.MapPut("/updateqtys/{ListId:min(1)}/{OwnerId}/{Rank:int}/{Qty:int?}", (int ListId, string OwnerId, int Rank, int? Qty, [FromBody] List<QtyElement> Qtys, [FromServices] BIRLContext context) =>
{
    //Locate the record in Qtys
    var theQty = Qtys.FirstOrDefault(q => q.Listid == ListId && q.Ownerid == OwnerId && q.Rank == Rank);

    if (theQty is not null)
    {
        theQty.Qty = Qty;
    }
    else
    {
        Qtys.Add(new()
        {
            Listid = ListId,
            Ownerid = OwnerId,
            Rank = Rank,
            Qty = Qty
        });

        Qtys.Sort((a, b) => a.Rank.CompareTo(b.Rank));
    }

    //Now save to database

    try
    {
        var deleteThese = context.ListsQtys.Where(q => q.OwnerId == OwnerId && q.ListId == ListId);

        context.ListsQtys.RemoveRange(deleteThese);

        foreach (var qty in Qtys)
        {
            context.ListsQtys.Add(new ListsQty
            {
                ListId = qty.Listid,
                OwnerId = qty.Ownerid,
                Rank = qty.Rank,
                Qty = qty.Qty
            });
        }

        context.SaveChanges();
    }
    catch (Exception ex)
    {
        return Results.Problem($"Exception:{ex.Message}\nDetails: {ex.InnerException.Message}");
    }

    return Results.Ok(Qtys);
})
.WithName("UpdateQtys")
.WithSummary("Updates the quantities for the specified list");

//Called from booklists_addedit.ts
listGrp.MapPut("/deleteqty/{ListId:min(1)}/{OwnerId}/{Rank:int}", (int ListId, string OwnerId, int Rank, [FromBody] List<QtyElement> Qtys, [FromServices] BIRLContext context) =>
{
    //Locate the record in Qtys
    var theQty = Qtys.FirstOrDefault(q => q.Listid == ListId && q.Ownerid == OwnerId && q.Rank == Rank);

    if (theQty is not null)
    {
        Qtys.Remove(theQty);
    }

    try
    {
        var deleteThis = context.ListsQtys.FirstOrDefault(q => q.OwnerId == OwnerId && q.ListId == ListId && q.Rank == Rank);

        context.ListsQtys.Remove(deleteThis);

        context.SaveChanges();
    }
    catch (Exception ex)
    {
        return Results.Problem($"Exception:{ex.Message}\nDetails: {ex.InnerException.Message}");
    }

    return Results.Ok(Qtys);
})
.WithName("DeleteQty")
.WithSummary("Deletes the quantity for the specified list and rank");

//Called from Books/Index.cshtml to get name of genre
genreGrp.MapGet("/genrename/{Id:min(1)}/{OwnerId}", (int Id, string OwnerId, [FromServices] BIRLContext context) =>
{
    var genre = context.Genres.AsNoTracking().FirstOrDefault(g => g.GenreId == Id && g.OwnerId == OwnerId);

    return Results.Text(genre?.GenreName);
})
.WithName("GenreName")
.WithSummary("Gets the name of the specified genre from the database");

//Called from Genres/Index.cshtml to update the number of books for each genre
genreGrp.MapGet("/genresnumbooks/{Ownerid}", (string Ownerid, [FromServices] BIRLContext context) =>
{
    IQueryable<GenreNumBooks> qryGenres = context.Genres.AsNoTracking().Where(g => g.OwnerId == Ownerid)
        .LeftJoin(context.BooksGenreLinks,
        genre => new { genre.OwnerId, genre.GenreId },
        genreLink => new { genreLink.OwnerId, genreLink.GenreId },
        (genre, genreLink) => new { genre, genreLink })
        .GroupBy(x => new { x.genre.GenreId, x.genre.OwnerId })
        .Select(g => new
        {
            g.Key.GenreId,
            g.Key.OwnerId,
            numBooks = g.Count(x => x.genreLink != null)
        })
        .OrderByDescending(g => g.GenreId)
        .Select(grp => new GenreNumBooks(grp.GenreId, grp.numBooks));
    try
    {
        GenreNumBooks[] result = [.. qryGenres];
        return Results.Ok(result);
    }
    catch (Exception ex)
    {
        return Results.Problem($"Exception:{ex.Message}\nDetails: {ex.InnerException?.Message}");
    }
})
.WithName("GenresNumBooks")
.WithSummary("Gets the number of books for each genre");

//Called from filters.ts to get the current BookFilter
apiGrp.MapGet("/getfilter/{OwnerId}", (string OwnerId, [FromServices] IOptionsValues options) =>
{
    options.Initialize(OwnerId);

    var filter = options.BookFilter;

    return filter != null ? Results.Ok(filter) : Results.NoContent();

})
.WithName("GetFilter")
.WithSummary("Gets the current BookFilter for the specified owner");

//Called from Reports/BooksAndLists.cshtml to save the report settings
apiGrp.MapPut("/listsreport/{OwnerId}/{oldListAge:int}/{maxModAge:int?}", (string OwnerId, int oldListAge, int? maxModAge, [FromServices] IOptionsValues options) =>
{
    try
    {
        options.Initialize(OwnerId);
        options.MaxModAge = maxModAge; options.OldListAge = oldListAge;
    }
    catch (Exception ex)
    {
        return Results.Problem($"Exception:{ex.Message}\nDetails: {ex.InnerException?.Message}");
    }

    return Results.NoContent();
})
.WithName("SaveListsReportSettings")
.WithSummary("Saves the report settings for the Books and Recent Lists report");

//Called from filters.ts to save a filter
configGrp.MapPut("/savefilter/{OwnerId}/{GroupId:min(1)}/{FilterId:min(0)}/{NewGroup:int}", (string OwnerId, int GroupId, int FilterId, int NewGroup, [FromBody] FilterUpdate filterUpdate, [FromServices] BIRLContext context) =>
{
    Filters filter = null;

    if (filterUpdate.Order < 1 || filterUpdate.Description.IsEmpty() || filterUpdate.Query.IsEmpty())
    {
        return Results.Problem("Filter order must be a positive integer, and description and query cannot be empty", statusCode: 400);
    }

    try
    {
        var FilterIds = context.Filters.AsNoTracking().Where(f => f.OwnerId == OwnerId).Select(f => f.FilterId).ToList();
        int newId = FilterIds.Count != 0 ? FilterIds.Max() + 1 : 1;

        // Implementation for saving filter
        filter = context.Filters.Where(f => f.OwnerId == OwnerId).FirstOrDefault(f => f.GroupId == GroupId && f.FilterId == FilterId);
        if (filter != null)
        {
            if (NewGroup != GroupId)
            {
                //Perform a delete and insert to move the filter to a new group
                context.Filters.Remove(filter);
                // Create new filter
                filter = new Filters
                {
                    OwnerId = OwnerId,
                    FilterId = newId,
                    GroupId = NewGroup,
                    SortOrder = filterUpdate.Order,
                    Description = filterUpdate.Description,
                    Query = filterUpdate.Query
                };

                context.Filters.Add(filter);
                context.SaveChanges();
            }
            else
            {
                //Update existing filter
                filter.SortOrder = filterUpdate.Order;
                filter.Description = filterUpdate.Description;
                filter.Query = filterUpdate.Query;
                filter.ModDate = DateTime.Now;

                context.SaveChanges();
            }
        }
        else
        {
            // Create new filter
            filter = new Filters
            {
                OwnerId = OwnerId,
                FilterId = newId,
                GroupId = GroupId,
                SortOrder = filterUpdate.Order,
                Description = filterUpdate.Description,
                Query = filterUpdate.Query
            };
            context.Filters.Add(filter);
            context.SaveChanges();
        }
    }
    catch (Exception ex)
    {
        return Results.Problem($"Exception:{ex.Message}\nDetails: {ex.InnerException.Message}", statusCode: 500);
    }

    return Results.NoContent();
})
.WithName("SaveFilter")
.WithSummary("Saves a filter");

//Called from filters.ts to delete a filter
configGrp.MapDelete("/deletefilter/{OwnerId}/{GroupId:min(1)}/{FilterId:min(1)}", (string OwnerId, int GroupId, int FilterId, [FromServices] BIRLContext context) =>
{
    try
    {
        var filter = context.Filters.FirstOrDefault(f => f.OwnerId == OwnerId && f.GroupId == GroupId && f.FilterId == FilterId);
        if (filter != null)
        {
            context.Filters.Remove(filter);
            context.SaveChanges();
        }
        else
        {
            return Results.NotFound("Filter not found");
        }
    }
    catch (Exception ex)
    {
        return Results.Problem($"Exception:{ex.Message}\nDetails: {ex.InnerException.Message}");
    }
    return Results.NoContent();
})
.WithName("DeleteFilter")
.WithSummary("Deletes a filter");

//Called from filters.ts to save a group
configGrp.MapPut("/savefiltergroup/{OwnerId}/{GroupId:min(0)}", (string OwnerId, int GroupId, [FromBody] FilterGroupUpdate groupUpdate, [FromServices] BIRLContext context) =>
{
    var GroupIds = context.FilterGroups.AsNoTracking().Where(g => g.OwnerId == OwnerId).Select(g => g.GroupId).ToList();
    int newGroupId = GroupIds.Count != 0 ? GroupIds.Max() + 1 : 1;

    try
    {
        var group = context.FilterGroups.Where(g => g.OwnerId == OwnerId).FirstOrDefault(g => g.GroupId == GroupId);
        if (group != null)
        {
            // Update existing group

            if (GroupId == 1)
            {
                group.GroupName = groupUpdate.GroupName;
                group.ModDate = DateTime.Now;
            }
            else if (groupUpdate.Order > 1 && !groupUpdate.GroupName.IsEmpty())
            {
                group.SortOrder = groupUpdate.Order;
                group.GroupName = groupUpdate.GroupName;
                group.ModDate = DateTime.Now;
            }
            else
            {
                return Results.Problem("Group Order must be greater than 1 and Group Name cannot be empty", statusCode: 400);
            }

            context.SaveChanges();
        }
        else if (groupUpdate.Order > 1 && !groupUpdate.GroupName.IsEmpty())
        {
            // Create new group
            group = new FilterGroups
            {
                OwnerId = OwnerId,
                GroupId = newGroupId,
                SortOrder = groupUpdate.Order,
                GroupName = groupUpdate.GroupName
            };

            context.FilterGroups.Add(group);
            context.SaveChanges();
        }
        else
        {
            return Results.Problem("Group Order must be greater than 1 and Group Name cannot be empty", statusCode: 400);
        }
    }
    catch (Exception ex)
    {
        return Results.Problem($"Exception:{ex.Message}\nDetails: {ex.InnerException.Message}");
    }
    return Results.NoContent();
})
.WithName("SaveFilterGroup")
.WithSummary("Saves a filter group");

//Called from filters.ts to obtain the groups to populate a select element
configGrp.MapGet("/getgroups/{OwnerId}", (string OwnerId, [FromServices] BIRLContext context) =>
{
    try
    {
        var groups = context.FilterGroups.AsNoTracking().OrderBy(g => g.SortOrder).ThenBy(g => g.GroupName).Where(g => g.OwnerId == OwnerId).ToArray();
        return Results.Ok(groups);
    }
    catch (Exception ex)
    {
        return Results.Problem($"Exception:{ex.Message}\nDetails: {ex.InnerException.Message}");
    }
})
.WithName("GetGroups")
.WithSummary("Gets the filter groups for the specified owner");

//Called from globals.ts to obtain the API path for a given API name
apiGrp.MapGet("/getapipath/{apiName}", (string apiName, [FromServices] IAPIService apiService) =>
{
    try
    {
        var apipath = apiService.GetApiPath(apiName);
        return Results.Ok(apipath);
    }
    catch (Exception ex)
    {
        return Results.Problem($"Exception: {ex.Message}");
    }
})
.WithName("GetApiPath")
.WithSummary("Gets the API path for a given API name");

#endregion

//app.MapStaticAssets();
app.MapRazorPages();
//.WithStaticAssets();
app.MapControllers();

app.Run();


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
using BIRL.Pages.Reports;
using IdentitySample.Logger;

#if COMPRESSION
using Microsoft.AspNetCore.ResponseCompression;
using System.IO.Compression;
#endif
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging.EventLog;
using System.Collections.Specialized;
using System.Globalization;
using System.Text.Json;
using System.Web;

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

builder.Services.AddScoped<IOptionsValues, OptionsJson>();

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

var apiGrp = app.MapGroup("/api");
var bookGrp = apiGrp.MapGroup("/books");
var authorGrp = apiGrp.MapGroup("/authors");
var listGrp = apiGrp.MapGroup("/lists");
var genreGrp = apiGrp.MapGroup("/genres");
var configGrp = apiGrp.MapGroup("/config");

//Note: The [From*] attributes below may be omitted.  The Razor framework will search for the sources.
//Adding the attributes explicitly improves efficiency.

//Called from books_index.ts when a book is added or updated to update the column header counts on the Books page
//if this option is on
bookGrp.MapPost("/updatecolumncounts/{jsonParams}", (string jsonParams, [FromBody] string sql, [FromServices] BIRLContext context) =>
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

    var books = qryBooks.Select(b => new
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
});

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
});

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
});

//Called from books_addedit.ts during Author unassignment
bookGrp.MapDelete("/removeauthor/{id:min(1)}/{DataOwner}", (int id, string DataOwner, [FromBody] List<Authors> AssignedAuthors) =>
{
    AssignedAuthors.Remove(AssignedAuthors.Find(a => a.Id == id && a.OwnerId == DataOwner));

    return Results.Ok(AssignedAuthors);
});

//Called from books_addedit.ts during Author refresh
bookGrp.MapPost("/refreshassignedauthors", ([FromBody] List<Authors> AssignedAuthors, [FromServices] BIRLContext context) =>
{
    AssignedAuthors ??= [];

    for (int i = 0; i < AssignedAuthors?.Count; i++)
    {
        if (context.Authors.Find(AssignedAuthors[i].Id, AssignedAuthors[i].OwnerId) is Author refAuthor)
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
});

//Called from books_addedit.ts during List assignment
bookGrp.MapPut("/addlist/{id:min(1)}/{DataOwner}", (int id, string DataOwner, [FromBody] List<Booklist> AssignedLists, [FromServices] BIRLContext context) =>
{
    AssignedLists ??= [];

    if (context.Lists.Find(id, DataOwner) is List theList)
    {
        AssignedLists.Add(new(theList, null, null, true));

        AssignedLists.Sort((a, b) => a.ListName.CompareTo(b.ListName));
    }

    return Results.Ok(AssignedLists);
});

//Called from books_addedit.ts during List unassignment
bookGrp.MapDelete("/removelist/{id:min(1)}/{DataOwner}", (int id, string DataOwner, [FromBody] List<Booklist> AssignedLists) =>
{
    AssignedLists.Remove(AssignedLists.Find(l => l.Listid.Equals(id) && l.Ownerid.Equals(DataOwner)));

    return Results.Ok(AssignedLists);
});

//Called from books_addedit.ts during List rank change
//Note: min(1) constraint on rank route parameter is a backstop to, and should match, min="1" constraint on the input in _AssignedListsPartial.cshtml
bookGrp.MapPut("/rankchanged/{id:min(1)}/{Ownerid}/{rank:min(1)?}", (int id, string Ownerid, int? rank, [FromBody] List<Booklist> AssignedLists) =>
{
    if (AssignedLists.Find(l => l.Listid == id && l.Ownerid == Ownerid) is Booklist theList)
    {
        theList.Rank = rank;
    }

    return Results.Ok(AssignedLists);
});

//Called from books_addedit.ts during Lists refresh
bookGrp.MapPost("/refreshlists", ([FromBody] List<Booklist> AssignedLists, [FromServices] BIRLContext context) =>
{
    AssignedLists ??= [];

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

    return Results.Ok(AssignedLists);
});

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
});

//Called from books_addedit.ts during Genre unassignment
bookGrp.MapDelete("/removegenre/{id:min(1)}/{DataOwner}", (int id, string DataOwner, [FromBody] List<Genre> AssignedGenres) =>
{
    AssignedGenres.Remove(AssignedGenres.Find(g => g.GenreId.Equals(id) && g.OwnerId.Equals(DataOwner)));

    return Results.Ok(AssignedGenres);
});

//Called from books_index.ts during Genre refresh
bookGrp.MapPost("/refreshgenres", ([FromBody] List<Genre> AssignedGenres, [FromServices] BIRLContext context) =>
{
    AssignedGenres ??= [];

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

    return Results.Ok(AssignedGenres);
});

//Called from books_addedit.ts LoadUnassignedAuthors function
bookGrp.MapPost("/unassignedauthors/{OwnerId}/{AuthorPattern}", (string OwnerId, string AuthorPattern, [FromBody] Authors[] AssignedAuthors, [FromServices] BIRLContext context) =>
{
    var decodedPattern = Uri.UnescapeDataString(AuthorPattern);

    List<int> assignedAuthorIds = AssignedAuthors != null ? [.. AssignedAuthors.Select(a => a.Id)] : [];

    // Refresh authors dropist
    var qryUnassignedAuthors = from a in context.Authors.AsNoTracking()
                               where a.OwnerId.Equals(OwnerId)
                               orderby a.AuthorName
                               select new Authors { Id = a.AuthorId, Name = a.AuthorName, OwnerId = a.OwnerId };

    if (decodedPattern != "*") // "*" passed from LoadUnassignedAuthors indicates no pattern
    {
        qryUnassignedAuthors = qryUnassignedAuthors.Where(a => a.Name.Contains(decodedPattern));
    }

    if (assignedAuthorIds.Count > 0)
    {
        qryUnassignedAuthors = qryUnassignedAuthors.Where(a => !assignedAuthorIds.Contains(a.Id));
    }

    var UnassignedAuthors = qryUnassignedAuthors.ToArray();

    return Results.Ok(UnassignedAuthors);
});

//Called from books_addedit.ts LoadUnassignedLists function
bookGrp.MapPost("/unassignedlists/{OwnerId}", (string OwnerId, [FromBody] Booklist[] AssignedLists, [FromServices] BIRLContext context) =>
{
    List<int> assignedListIds = AssignedLists != null ? AssignedLists.Select(l => l.Listid).ToList() : [];

    IQueryable<List> qryUnassignedLists = from l in context.Lists.AsNoTracking()
                                          where l.OwnerId.Equals(OwnerId)
                                          orderby l.ListName
                                          select l;

    if (assignedListIds.Count > 0)
    {
        qryUnassignedLists = qryUnassignedLists.Where(l => !assignedListIds.Contains(l.ListId));
    }

    var UnassignedLists = qryUnassignedLists.Select(l => new Booklist
    {
        //This is all we need for the droplist
        Listid = l.ListId,
        ListName = l.ListName
    }).ToArray();

    return Results.Ok(UnassignedLists);
});

//Called from books_addedit.ts LoadUnassignedGenres function
bookGrp.MapPost("/unassignedgenres/{OwnerId}", (string OwnerId, [FromBody] Genre[] AssignedGenres, [FromServices] BIRLContext context) =>
{
    List<int> assignedGenreIds = AssignedGenres != null ? AssignedGenres.Select(g => g.GenreId).ToList() : [];

    //Refresh Genres droplist

    IQueryable<Genre> qryUnassignedGenres = from g in context.Genres.AsNoTracking()
                                            where g.OwnerId.Equals(OwnerId)
                                            orderby g.GenreName
                                            select g;

    if (assignedGenreIds.Count > 0)
    {
        qryUnassignedGenres = qryUnassignedGenres.Where(g => !assignedGenreIds.ToList().Contains(g.GenreId));
    }

    var UnassignedGenres = qryUnassignedGenres.ToArray();

    return Results.Ok(UnassignedGenres);
});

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
});

//Called from Authors/Index.cshtml to update the number of books for each author
authorGrp.MapGet("/authorsnumbooks/{OwnerId}", (string OwnerId, [FromServices] BIRLContext context) =>
{
    IQueryable<AuthorNumBooks> qryAuthors = context.Authors.Where(a => a.OwnerId == OwnerId)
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
        var result = qryAuthors.ToList();
        return Results.Ok(result);

    }
    catch (Exception ex)
    {
        return Results.Problem($"Exception:{ex.Message}\nDetails: {ex.InnerException?.Message}");
    }
});

//Called from Authors/Edit page to update the number of books for the author
authorGrp.MapGet("/updatebooks/{AuthorId:min(1)}/{Ownerid}", (int AuthorId, string Ownerid, [FromServices] BIRLContext context) =>
{
    try
    {
        int NumBooks = context.BooksAuthorsLinks.Where(a => a.OwnerId == Ownerid && a.AuthorId == AuthorId).Count();

        return Results.Ok(NumBooks);
    }
    catch (Exception ex)
    {
        return Results.Problem($"Exception:{ex.Message}\nDetails: {ex.InnerException?.Message}");
    }
});

//Called from Authors Add or Edit page when pasting into the Description field
authorGrp.MapPost("/striprefs", ([FromBody] string instr) =>
{
    return Results.Text(Refs.StripRefs(instr).outstr);
});

//Called from books_index.ts and booksandlists.tsto get author record for a given authorid and ownerid
authorGrp.MapGet("/author/{Id:min(1)}/{OwnerId}", (int Id, string OwnerId, [FromServices] BIRLContext context) =>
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
});

//Called from authors_index.ts to determine whether an author should be displayed (i.e. is not filtered out) on the Authors page
authorGrp.MapGet("/isauthorvisible/{AuthorId:min(1)}/{OwnerId}/{AuthorFilter:int}/{*others}", (int AuthorId, string OwnerId, int AuthorFilter, string others, [FromServices] BIRLContext context) =>
{
    bool isVisible = false;
    int? MinBooks = null;
    int? MaxBooks = null;
    string Search = null;
    string SearchIn = null;

    if (others != null)
    {
        Uri uri = new($"https://example.com?param1=1{others}");
        NameValueCollection queryParams = HttpUtility.ParseQueryString(uri.Query);
        MinBooks = int.TryParse(queryParams["MinBooks"], out int minBooks) ? minBooks : null;
        MaxBooks = int.TryParse(queryParams["MaxBooks"], out int maxBooks) ? maxBooks : null;
        Search = queryParams["Search"];
        SearchIn = queryParams["SearchIn"];
    }

    IQueryable<AuthorItem> qry = AuthorsModel.GetQuery(context, OwnerId, MinBooks, MaxBooks, Search, SearchIn);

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
});

//Called from authors_index.ts to get the list of authorids that are visible (i.e. not filtered out) on the Authors page
authorGrp.MapGet("/allvisibleids/{OwnerId}/{AuthorFilter:int}/{*others}", (string OwnerId, int AuthorFilter, string others, [FromServices] BIRLContext context) =>
{
    int? MinBooks = null;
    int? MaxBooks = null;
    string Search = null;
    string SearchIn = null;


    if (others != null)
    {
        Uri uri = new($"https://example.com?param1=1{others}");
        NameValueCollection queryParams = HttpUtility.ParseQueryString(uri.Query);
        MinBooks = int.TryParse(queryParams["MinBooks"], out int minBooks) ? minBooks : null;
        MaxBooks = int.TryParse(queryParams["MaxBooks"], out int maxBooks) ? maxBooks : null;
        Search = queryParams["Search"];
        SearchIn = queryParams["SearchIn"];
    }

    int[] AuthorIds = [];
    List<AuthorItem> AuthorList = [];

    IQueryable<AuthorItem> qry = AuthorsModel.GetQuery(context, OwnerId, MinBooks, MaxBooks, Search, SearchIn);
    AuthorList = [.. qry.AsNoTracking()];

    AuthorList = (AuthorFilterType)AuthorFilter switch
    {
        AuthorFilterType.NoDescription => [.. AuthorList.Where(a => a.Description.IsEmpty())],
        AuthorFilterType.NoBorn => [.. AuthorList.Where(a => a.Born.IsEmpty())],
        AuthorFilterType.References => [.. AuthorList.Where(a => !a.Description.IsEmpty() && Refs.RegexReferences().IsMatch(a.Description))],
        _ => AuthorList
    };

    AuthorIds = [.. AuthorList.Select(a => a.AuthorId)];
    return Results.Ok(AuthorIds);
});

//Called from BooksAndLists report when a book list has been updated
listGrp.MapGet("/list/{Id:min(1)}/{OwnerId}", (int Id, string OwnerId, [FromServices] BIRLContext context) =>
{
    var list = context.Lists.Find(Id, OwnerId);

    return Results.Ok(list);
});

//Called from Booklists/Index.cshtml to update the number of books for each list
listGrp.MapGet("/listsnumbooks/{Ownerid}", (string Ownerid, [FromServices] BIRLContext context) =>
{
    IQueryable<ListNumBooks> qryLists = context.Lists.Where(l => l.OwnerId == Ownerid)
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
        var result = qryLists.ToList();

        return Results.Ok(result);

    }
    catch (Exception ex)
    {
        return Results.Problem($"Exception:{ex.Message}\nDetails: {ex.InnerException?.Message}");
    }
});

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
});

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
        var deleteThis = context.ListsQtys.Where(q => q.OwnerId == OwnerId && q.ListId == ListId && q.Rank == Rank).FirstOrDefault();

        context.ListsQtys.Remove(deleteThis);

        context.SaveChanges();
    }
    catch (Exception ex)
    {
        return Results.Problem($"Exception:{ex.Message}\nDetails: {ex.InnerException.Message}");
    }

    return Results.Ok(Qtys);
});

//Called from booksbylistandrank.ts
listGrp.MapGet("updatelistqtys/{OwnerId}/{ListId:min(1)?}", (string OwnerId, int? ListId, [FromServices] BIRLContext context) =>
{
    IQueryable<BooksByListAndRankModelItem> qry = from lists in context.Lists.Select(l => new { l.ListId, l.OwnerId })
                                                  join listLinks in context.BooksListsLinks
                                                  on new { lists.OwnerId, lists.ListId } equals new { listLinks.OwnerId, listLinks.ListId } into linksGrp
                                                  from link in linksGrp.DefaultIfEmpty()
                                                  select new { lists, link } into listGrp
                                                  group listGrp by new { listGrp.lists.ListId, listGrp.link.Rank, listGrp.lists.OwnerId } into grp
                                                  select new
                                                  {
                                                      grp.Key.ListId,
                                                      grp.Key.Rank,
                                                      NumBooks = grp.Count(g => g.link != null),
                                                      grp.Key.OwnerId
                                                  } into grp2
                                                  join lists in context.Lists.Include(l => l.ListsQtys) on new { grp2.ListId, grp2.OwnerId } equals new { lists.ListId, lists.OwnerId } into grp3
                                                  from theJoin in grp3
                                                  where theJoin.OwnerId.Equals(OwnerId)
                                                  orderby theJoin.ListName, (grp2.Rank == null) descending, grp2.Rank
                                                  select new BooksByListAndRankModelItem
                                                  {
                                                      listName = theJoin.ListName,
                                                      listId = theJoin.ListId,
                                                      listDescription = theJoin.Description,
                                                      rank = grp2.Rank,
                                                      numBooks = grp2.NumBooks,
                                                      qty = theJoin.ListsQtys.FirstOrDefault(q => q.Rank == grp2.Rank).Qty,
                                                      ownerId = grp2.OwnerId
                                                  };

    if (ListId.HasValue)
    {
        qry = qry.Where(l => l.listId == ListId);
    }

    BooksByListAndRankModelItem[] results = qry.AsNoTracking().ToArray();

    return Results.Ok(results);

});

//Called from Books/Index.cshtml to get name of genre
genreGrp.MapGet("/genrename/{Id:min(1)}/{OwnerId}", (int Id, string OwnerId, [FromServices] BIRLContext context) =>
{
    var genre = context.Genres.Find(Id, OwnerId);

    return Results.Text(genre?.GenreName);
});

//Called from Genres/Index.cshtml to update the number of books for each genre
genreGrp.MapGet("/genresnumbooks/{Ownerid}", (string Ownerid, [FromServices] BIRLContext context) =>
{
    IQueryable<GenreNumBooks> qryGenres = context.Genres.Where(g => g.OwnerId == Ownerid)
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
        var result = qryGenres.ToList();
        return Results.Ok(result);
    }
    catch (Exception ex)
    {
        return Results.Problem($"Exception:{ex.Message}\nDetails: {ex.InnerException?.Message}");
    }
});

//Called from filters.ts to get the current BookFilter
apiGrp.MapGet("/getfilter/{OwnerId}", (string OwnerId, [FromServices] IOptionsValues options) =>
{
    options.Initialize(OwnerId);

    var filter = options.BookFilter;

    return filter != null ? Results.Ok(filter) : Results.NoContent();

});

//Called from books_index.ts to save a newly selected filter
apiGrp.MapPut("/selectfilter/{GroupId:int}/{FilterId:int}/{OwnerId?}", (int GroupId, int FilterId, string OwnerId, [FromServices] IOptionsValues options) =>
{
    if (OwnerId is null)
    {
        return Results.Problem("OwnerId is missing", statusCode: 400);
    }

    if (GroupId < 0 || FilterId < 0)
    {
        return Results.Problem("GroupId and FilterId must be >= 0", statusCode: 400);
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
});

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
        return Results.Problem($"Exception:{ex.Message}\nDetails: {ex.InnerException.Message}");
    }

    return Results.NoContent();
});
//Called from filters.ts to save a filter
configGrp.MapPut("/savefilter/{OwnerId}/{GroupId:int}/{FilterId:int}/{NewGroup:int}", (string OwnerId, int GroupId, int FilterId, int NewGroup, [FromBody] FilterUpdate filterUpdate, [FromServices] BIRLContext context) =>
{
    Filters filter = null;

    if (OwnerId == "*")
    {
        return Results.Problem("OwnerId is missing", statusCode: 400);
    }

    if (filterUpdate.Order < 1 || filterUpdate.Description.IsEmpty() || filterUpdate.Query.IsEmpty())
    {
        return Results.Problem("Filter order must be a positive integer, and description and query cannot be empty", statusCode: 400);
    }

    try
    {
        // Implementation for saving filter
        filter = context.Filters.FirstOrDefault(f => f.OwnerId == OwnerId && f.GroupId == GroupId && f.FilterId == FilterId);
        if (filter != null)
        {
            if (NewGroup > 0)
            {
                //Perform a delete and insert to move the filter to a new group
                context.Filters.Remove(filter);

                var theFilters = context.Filters.Where(f => f.OwnerId == OwnerId && f.GroupId == NewGroup);
                var newId = theFilters.Any() ? theFilters.Max(f => f.FilterId) + 1 : 1;

                // Create new filter
                filter = new Filters
                {
                    FilterId = newId,
                    OwnerId = OwnerId,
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
            var theFilters = context.Filters.Where(f => f.OwnerId == OwnerId && f.GroupId == GroupId);
            var newId = theFilters.Any() ? theFilters.Max(f => f.FilterId) + 1 : 1;
            // Create new filter
            filter = new Filters
            {
                FilterId = newId,
                OwnerId = OwnerId,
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
});

//Called from filters.ts to delete a filter
configGrp.MapDelete("/deletefilter/{OwnerId}/{GroupId:int}/{FilterId:int}", (string OwnerId, int GroupId, int FilterId, [FromServices] BIRLContext context) =>
{
    if (OwnerId == "*")
    {
        return Results.Problem("OwnerId is missing", statusCode: 400);
    }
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
});

//Called from filters.ts to save a group
configGrp.MapPut("/savefiltergroup/{OwnerId}/{GroupId:int}", (string OwnerId, int GroupId, [FromBody] FilterGroupUpdate groupUpdate, [FromServices] BIRLContext context) =>
{
    if (OwnerId == "*")
    {
        return Results.Problem("OwnerId is missing", statusCode: 400);
    }

    try
    {
        var group = context.FilterGroups.FirstOrDefault(g => g.OwnerId == OwnerId && g.GroupId == GroupId);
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
            var theGroups = context.FilterGroups.Where(g => g.OwnerId == OwnerId);
            var newGroupId = theGroups.Any() ? theGroups.Max(g => g.GroupId) + 1 : 1;
            // Create new group

            group = new FilterGroups
            {
                GroupId = newGroupId,
                OwnerId = OwnerId,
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
});

//Called from filters.ts to obtain the groups to populate a select element
configGrp.MapGet("/getgroups/{OwnerId}", (string OwnerId, [FromServices] BIRLContext context) =>
{
    if (OwnerId == "*")
    {
        return Results.Problem("OwnerId is missing", statusCode: 400);
    }
    try
    {
        var groups = context.FilterGroups.AsNoTracking().OrderBy(g => g.SortOrder).ThenBy(g => g.GroupName).Where(g => g.OwnerId == OwnerId).ToArray();
        return Results.Ok(groups);
    }
    catch (Exception ex)
    {
        return Results.Problem($"Exception:{ex.Message}\nDetails: {ex.InnerException.Message}");
    }
});

#endregion

//app.MapStaticAssets();
app.MapRazorPages();
//.WithStaticAssets();
app.MapControllers();

app.Run();


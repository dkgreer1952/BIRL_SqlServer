using Microsoft.EntityFrameworkCore.Diagnostics;

namespace BIRL.Models;
public partial class BIRLContext : DbContext
{
    public BIRLContext()
    {
    }

    public BIRLContext(DbContextOptions<BIRLContext> options)
        : base(options)
    {
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
    }

    public virtual DbSet<ActivityLog> ActivityLogs { get; set; }
    public virtual DbSet<Author> Authors { get; set; }
    public virtual DbSet<BirlTitlesAndAuthor> BirlTitlesAndAuthors { get; set; }
    public virtual DbSet<Book> Books { get; set; }
    public virtual DbSet<BooksAuthorsLink> BooksAuthorsLinks { get; set; }
    public virtual DbSet<BooksGenreLink> BooksGenreLinks { get; set; }
    public virtual DbSet<BooksListsLink> BooksListsLinks { get; set; }
    public virtual DbSet<FilterGroups> FilterGroups { get; set; }
    public virtual DbSet<Filters> Filters { get; set; }
    public virtual DbSet<Genre> Genres { get; set; }
    public virtual DbSet<List> Lists { get; set; }
    public virtual DbSet<ListsQty> ListsQtys { get; set; }
    public virtual DbSet<Sort> Sort { get; set; }
    public virtual DbSet<Options> Options { get; set; }
    public virtual DbSet<BirlBooksByListAndRank> BirlBooksByListAndRank { get; set; }
    public virtual DbSet<GenreBooks> GenreBooks { get; set; }
    public virtual DbSet<AuthorBooks> AuthorBooks { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.ConfigureWarnings(warnings =>
        warnings.Ignore(CoreEventId.RowLimitingOperationWithoutOrderByWarning));
        optionsBuilder.EnableSensitiveDataLogging();
    }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        modelBuilder.Entity<ActivityLog>(entity =>
        {
            entity.ToTable("Activity_Log");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Entry)
                .HasMaxLength(2048)
                .IsUnicode(false);
            entity.Property(e => e.LogDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Log_Date");
            entity.Property(e => e.Moddate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Status)
                .HasMaxLength(2048)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Author>(entity =>
        {
            entity.HasKey(e => new { e.AuthorId, e.OwnerId });

            entity.HasIndex(e => new { e.OwnerId, e.AuthorName }, "UK_Authors").IsUnique();
            entity.HasIndex(e => new { e.AuthorName }, "IX_AuthorNameAsc");
            entity.HasIndex(e => new { e.AuthorName }, "IX_AuthorNameDesc").IsDescending();

            entity.Property(e => e.OwnerId).HasMaxLength(256);
            entity.Property(e => e.Aka).HasMaxLength(255);
            entity.Property(e => e.AuthorName)
                .IsRequired()
                .HasMaxLength(255);
            entity.Property(e => e.Born)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.ChangeCheck)
                .IsRequired()
                .IsRowVersion()
                .IsConcurrencyToken();
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())", "DF_Authors_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.Died)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.Description).HasColumnType("nvarchar(max)");
            entity.Property(e => e.Moddate)
                .HasDefaultValueSql("(getdate())", "DF_Authors_Moddate")
                .HasColumnType("datetime");
            entity.Property(e => e.Role)
                .HasMaxLength(20)
                .IsUnicode(false);
        });


        modelBuilder.Entity<BirlTitlesAndAuthor>(entity =>
        {
            entity.ToView("BIRL_TitlesAndAuthors");
            entity.HasKey(e => new { e.BookId, e.OwnerId });
            entity.Property(e => e.Acquired).HasColumnType("datetime");
            entity.Property(e => e.AuthorName).HasMaxLength(4000);
            entity.Property(e => e.Comments).HasMaxLength(1000);
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.Description).HasColumnType("nvarchar(max)");
            entity.Property(e => e.Edition)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.FirstPublished)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Genre)
                .HasMaxLength(8000)
                .IsUnicode(false);
            entity.Property(e => e.Hardcover)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Isbn)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ISBN");
            entity.Property(e => e.Kindle)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ModDate).HasColumnType("datetime");
            entity.Property(e => e.Nook)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.OwnerId)
                .IsRequired()
                .HasMaxLength(256);
            entity.Property(e => e.Paperback)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.PreviewUrl)
                .HasMaxLength(1024)
                .IsUnicode(false)
                .HasColumnName("Preview_URL");
            entity.Property(e => e.Published)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Read).HasColumnType("datetime");
            entity.Property(e => e.ThumbnailUrl)
                .HasMaxLength(1024)
                .IsUnicode(false)
                .HasColumnName("Thumbnail_URL");
            entity.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(255);
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(e => new { e.BookId, e.OwnerId });

            entity.Property(e => e.OwnerId).HasMaxLength(256);
            entity.Property(e => e.Acquired).HasColumnType("datetime");
            entity.Property(e => e.BookCoverSize).HasComputedColumnSql("(datalength([BookCover]))", false);
            entity.Property(e => e.ChangeCheck)
                .IsRequired()
                .IsRowVersion()
                .IsConcurrencyToken();
            entity.Property(e => e.Comments).HasMaxLength(1000);
            entity.Property(e => e.Description)
                .HasColumnType("nvarchar(max)");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())", "DF_Books_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.Edition)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.FirstPublished)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Hardcover)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Isbn)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ISBN");
            entity.Property(e => e.Kindle)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.ModDate)
                .HasDefaultValueSql("(getdate())", "DF_Books_ModDate")
                .HasColumnType("datetime");
            entity.Property(e => e.Nook)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Paperback)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.PreviewUrl)
                .HasMaxLength(1024)
                .IsUnicode(false)
                .HasColumnName("Preview_URL");
            entity.Property(e => e.Published)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Read).HasColumnType("datetime");
            entity.Property(e => e.ThumbnailUrl)
                .HasMaxLength(1024)
                .IsUnicode(false)
                .HasColumnName("Thumbnail_URL");
            entity.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(255);
        });

        modelBuilder.Entity<BooksAuthorsLink>(entity =>
        {
            entity.HasKey(e => new { e.BookId, e.AuthorId, e.OwnerId });

            entity.ToTable("BooksAuthorsLink");

            entity.Property(e => e.OwnerId).HasMaxLength(256);

            entity.Property(e => e.CreateDate).HasColumnType("datetime")
                            .HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Author)
                .WithMany(p => p.BooksAuthorsLinks)
                .HasForeignKey(d => new { d.AuthorId, d.OwnerId })
                .HasConstraintName("FK_BookAuthor");

            entity.HasOne(d => d.Book)
                .WithMany(p => p.BooksAuthorsLinks)
                .HasForeignKey(d => new { d.BookId, d.OwnerId })
                .HasConstraintName("FK_AuthorBook");
        });

        modelBuilder.Entity<BooksGenreLink>(entity =>
        {
            entity.HasKey(e => new { e.BookId, e.GenreId, e.OwnerId });

            entity.ToTable("BooksGenreLink");

            entity.Property(e => e.OwnerId).HasMaxLength(256);

            entity.Property(e => e.CreateDate).HasColumnType("datetime")
                            .HasDefaultValueSql("(getdate())");


            entity.HasOne(d => d.Book)
                .WithMany(p => p.BooksGenreLinks)
                .HasForeignKey(d => new { d.BookId, d.OwnerId })
                .HasConstraintName("FK_Genre_Book");

            entity.HasOne(d => d.Genre)
                .WithMany(p => p.BooksGenreLinks)
                .HasForeignKey(d => new { d.GenreId, d.OwnerId })
                .HasConstraintName("FK_Book_Genre");
        });

        modelBuilder.Entity<BooksListsLink>(entity =>
        {
            entity.HasKey(e => new { e.BookId, e.ListId, e.OwnerId });

            entity.ToTable("BooksListsLink");

            entity.Property(e => e.OwnerId).HasMaxLength(256);

            entity.Property(e => e.CreateDate)
                .HasColumnType("datetime")
                .HasDefaultValueSql("(getdate())");

            entity.Property(e => e.Moddate)
                .HasColumnType("datetime")
                .HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Book)
                .WithMany(p => p.BooksListsLinks)
                .HasForeignKey(d => new { d.BookId, d.OwnerId })
                .HasConstraintName("FK_List_Book");

            entity.HasOne(d => d.List)
                .WithMany(p => p.BooksListsLinks)
                .HasForeignKey(d => new { d.ListId, d.OwnerId })
                .HasConstraintName("FK_Book_List");
        });

        modelBuilder.Entity<FilterGroups>(entity =>
        {
            entity.HasKey(e => new { e.GroupId, e.OwnerId });

            entity.Property(e => e.OwnerId).HasMaxLength(256);
            entity.Property(e => e.CreateDate)
                .HasColumnType("datetime")
                .HasDefaultValueSql("(getdate())");
            entity.Property(e => e.GroupName)
                .IsRequired()
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ModDate)
                .HasColumnType("datetime")
                .HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<Filters>(entity =>
        {
            entity.HasKey(e => new { e.FilterId, e.GroupId, e.OwnerId });

            entity.Property(e => e.OwnerId).HasMaxLength(256);
            entity.Property(e => e.CreateDate)
                .HasColumnType("datetime")
                .HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Description)
                .IsRequired()
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ModDate)
                .HasColumnType("datetime")
                .HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Query)
                .IsRequired()
                .HasMaxLength(2048)
                .IsUnicode(false);

            entity.HasOne(d => d.FilterGroups).WithMany(p => p.Filters)
                .HasForeignKey(d => new { d.GroupId, d.OwnerId })
                .HasConstraintName("FK_Filters_FilterGroups");
        });

        modelBuilder.Entity<Genre>(entity =>
        {
            entity.HasKey(e => new { e.GenreId, e.OwnerId });

            entity.Property(e => e.OwnerId).HasMaxLength(256);

            entity.Property(e => e.CreateDate).HasColumnType("datetime")
                            .HasDefaultValueSql("(getdate())");


            entity.Property(e => e.GenreName)
                .IsRequired()
                .HasMaxLength(35)
                .IsUnicode(false);

            entity.Property(e => e.Moddate).HasColumnType("datetime")
                            .HasDefaultValueSql("(getdate())");

        });

        modelBuilder.Entity<List>(entity =>
        {
            entity.HasKey(e => new { e.ListId, e.OwnerId });

            entity.HasIndex(e => new { e.ListName, e.OwnerId }, "UK_ListName").IsUnique();

            entity.Property(e => e.OwnerId).HasMaxLength(256);
            entity.Property(e => e.ChangeCheck)
                .IsRequired()
                .IsRowVersion()
                .IsConcurrencyToken();
            entity.Property(e => e.Comments)
                .HasMaxLength(2048)
                .IsUnicode(false);
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())", "DF_Lists_CreateDate")
                .HasColumnType("datetime");
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.ListName)
                .IsRequired()
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ListUrl)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("ListURL");
            entity.Property(e => e.Moddate)
                .HasDefaultValueSql("(getdate())", "DF_Lists_Moddate")
                .HasColumnType("datetime");
            entity.Property(e => e.Status)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.YearRanks)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("Year_Ranks");
        });

        modelBuilder.Entity<ListsQty>(entity =>
        {
            entity.HasKey(e => new { e.ListId, e.Rank, e.OwnerId });

            entity.ToTable("Lists_Qty");

            entity.Property(e => e.OwnerId).HasMaxLength(256);

            entity.HasOne(d => d.List).WithMany(p => p.ListsQtys)
                .HasForeignKey(d => new { d.ListId, d.OwnerId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Qty_List");
        });

        modelBuilder.Entity<Sort>(entity =>
        {
            entity.HasKey(e => new { e.SortCol, e.OwnerId });

            entity.Property(e => e.SortCol)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.OwnerId).HasMaxLength(256);
            entity.Property(e => e.AscOrder)
                .IsRequired()
                .HasMaxLength(2048)
                .IsUnicode(false)
                .HasColumnName("Asc_Order");
            entity.Property(e => e.CreateDate)
                .HasColumnType("datetime")
                .HasDefaultValueSql("(getdate())");
            entity.Property(e => e.DescOrder)
                .IsRequired()
                .HasMaxLength(2048)
                .IsUnicode(false)
                .HasColumnName("Desc_Order");
            entity.Property(e => e.ModDate)
                .HasColumnType("datetime")
                .HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<Options>(entity =>
        {
            entity.HasKey(e => new { e.ConfigCategory, e.ConfigKey, e.OwnerId });

            entity.ToTable(tb =>
            {
                tb.HasTrigger("TrgEditOption");
                tb.HasTrigger("TrgInsertOption");
            });

            entity.Property(e => e.ConfigCategory)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.ConfigKey)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.OwnerId).HasMaxLength(256);
            entity.Property(e => e.ConfigValue)
                .HasMaxLength(2048)
                .IsUnicode(false);
            entity.Property(e => e.CreateDate)
                .HasColumnType("datetime")
                .HasDefaultValueSql("(getdate())");
            entity.Property(e => e.ModDate)
                .HasColumnType("datetime")
                .HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<BirlBooksByListAndRank>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("BIRL_BooksByListAndRank");

            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.ListName)
                .IsRequired()
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.OwnerId)
                .IsRequired()
                .HasMaxLength(256);
            entity.Property(e => e.Rank).HasColumnName("rank");
            entity.Property(e => e.YearRanks)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("Year_Ranks");
        });

        modelBuilder.Entity<GenreBooks>().HasNoKey();

        modelBuilder.Entity<AuthorBooks>().HasNoKey();

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

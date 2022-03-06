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
    public virtual DbSet<ActivityLog> ActivityLogs { get; set; }
    public virtual DbSet<Author> Authors { get; set; }
    public virtual DbSet<BirlAuthorsNumBook> BirlAuthorsNumBooks { get; set; }
    public virtual DbSet<BirlAuthorsWithoutBook> BirlAuthorsWithoutBooks { get; set; }
    public virtual DbSet<BirlBooksListsReport> BirlBooksListsReports { get; set; }
    public virtual DbSet<BirlDuplicateIsbnReport> BirlDuplicateIsbnReports { get; set; }
    public virtual DbSet<BirlDuplicateTitle> BirlDuplicateTitles { get; set; }
    public virtual DbSet<BirlList> BirlLists { get; set; }
    public virtual DbSet<BirlTitlesAndAuthor> BirlTitlesAndAuthors { get; set; }
    public virtual DbSet<Birlconfig> Birlconfigs { get; set; }
    public virtual DbSet<Book> Books { get; set; }
    public virtual DbSet<BookIdAuthor> BookIdAuthors { get; set; }
    public virtual DbSet<BookIdGenre> BookIdGenres { get; set; }
    public virtual DbSet<BookIdList> BookIdLists { get; set; }
    public virtual DbSet<BooksAuthorsLink> BooksAuthorsLinks { get; set; }
    public virtual DbSet<BooksGenreLink> BooksGenreLinks { get; set; }
    public virtual DbSet<BooksListsLink> BooksListsLinks { get; set; }
    public virtual DbSet<Filter> Filters { get; set; }
    public virtual DbSet<Genre> Genres { get; set; }
    public virtual DbSet<List> Lists { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
#if DEBUG
        optionsBuilder.EnableSensitiveDataLogging();
#endif
    }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ActivityLog>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.Type });

            entity.ToTable("Activity_Log");

            entity.Property(e => e.Type)
                .HasMaxLength(25)
                .IsUnicode(false);

            entity.Property(e => e.Entry)
                .HasMaxLength(2048)
                .IsUnicode(false);

            entity.Property(e => e.LogDate)
                .HasColumnType("datetime")
                .HasColumnName("Log_Date");
        });

        modelBuilder.Entity<Author>(entity =>
        {
            entity.HasKey(e => new { e.AuthorId, e.OwnerId });

            entity.HasIndex(e => new { e.OwnerId, e.AuthorName }, "UK_Authors")
                .IsUnique();

            entity.Property(e => e.OwnerId).HasMaxLength(256);

            entity.Property(e => e.AuthorName)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(e => e.Born)
                .HasMaxLength(25)
                .IsUnicode(false);

            entity.Property(e => e.CreateDate).HasColumnType("datetime");

            entity.Property(e => e.Description).HasColumnType("ntext");

            entity.Property(e => e.Died)
                .HasMaxLength(25)
                .IsUnicode(false);

            entity.Property(e => e.Moddate).HasColumnType("datetime");
        });

        modelBuilder.Entity<BirlAuthorsNumBook>(entity =>
        {
            entity.HasNoKey();

            entity.ToView("BIRL_Authors_NumBooks");

            entity.Property(e => e.AuthorName)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(e => e.OwnerId)
                .IsRequired()
                .HasMaxLength(256);
        });

        modelBuilder.Entity<BirlAuthorsWithoutBook>(entity =>
        {
            entity.HasNoKey();

            entity.ToView("BIRL_Authors_Without_Books");

            entity.Property(e => e.AuthorName)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(e => e.Moddate).HasColumnType("datetime");

            entity.Property(e => e.OwnerId)
                .IsRequired()
                .HasMaxLength(256);
        });

        modelBuilder.Entity<BirlBooksListsReport>(entity =>
        {
            entity.HasNoKey();

            entity.ToView("BIRL_Books_Lists_Report");

            entity.Property(e => e.AuthorName).HasMaxLength(4000);

            entity.Property(e => e.FirstPublished)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.Property(e => e.Have)
                .HasMaxLength(1)
                .IsUnicode(false);

            entity.Property(e => e.OwnerId)
                .IsRequired()
                .HasMaxLength(256);

            entity.Property(e => e.Read)
                .HasMaxLength(1)
                .IsUnicode(false);

            entity.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(255);
        });

        modelBuilder.Entity<BirlDuplicateIsbnReport>(entity =>
        {
            entity.HasNoKey();

            entity.ToView("BIRL_Duplicate_ISBN_Report");

            entity.Property(e => e.AuthorName).HasMaxLength(4000);

            entity.Property(e => e.Isbn)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ISBN");

            entity.Property(e => e.OwnerId)
                .IsRequired()
                .HasMaxLength(256);

            entity.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(255);
        });

        modelBuilder.Entity<BirlDuplicateTitle>(entity =>
        {
            entity.HasNoKey();

            entity.ToView("BIRL_Duplicate_Titles");

            entity.Property(e => e.Acquired).HasColumnType("date");

            entity.Property(e => e.AuthorName).HasMaxLength(4000);

            entity.Property(e => e.Edition)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.Property(e => e.FirstPublished)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.Property(e => e.Isbn)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ISBN");

            entity.Property(e => e.OwnerId)
                .IsRequired()
                .HasMaxLength(256);

            entity.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(255);
        });

        modelBuilder.Entity<BirlList>(entity =>
        {
            entity.HasNoKey();

            entity.ToView("BIRL_Lists");

            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.Property(e => e.ListId)
                .IsRequired();

            entity.Property(e => e.ListName)
                .IsRequired()
                .HasMaxLength(10)
                .IsUnicode(false);

            entity.Property(e => e.ListUrl)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("ListURL");

            entity.Property(e => e.OwnerId)
                .IsRequired()
                .HasMaxLength(256);
        });

        modelBuilder.Entity<BirlTitlesAndAuthor>(entity =>
        {
            entity.HasNoKey();

            entity.ToView("BIRL_TitlesAndAuthors");

            entity.Property(e => e.Acquired).HasColumnType("date");

            entity.Property(e => e.AuthorName).HasMaxLength(4000);

            entity.Property(e => e.Comments).HasMaxLength(1000);

            entity.Property(e => e.CreateDate).HasColumnType("datetime");

            entity.Property(e => e.Description).HasColumnType("ntext");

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

            entity.Property(e => e.Have)
                .HasMaxLength(1)
                .IsUnicode(false);

            entity.Property(e => e.Isbn)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ISBN");

            entity.Property(e => e.Kindle)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();

            entity.Property(e => e.Moddate).HasColumnType("datetime");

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

            entity.Property(e => e.Read).HasColumnType("date");

            entity.Property(e => e.ThumbnailUrl)
                .HasMaxLength(1024)
                .IsUnicode(false)
                .HasColumnName("Thumbnail_URL");

            entity.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(255);
        });

        modelBuilder.Entity<Birlconfig>(entity =>
        {
            entity.HasKey(e => new { e.Configcategory, e.ConfigKey, e.OwnerId, e.Sortdir });

            entity.ToTable("BIRLCONFIG");

            entity.Property(e => e.Configcategory)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("CONFIGCATEGORY");

            entity.Property(e => e.ConfigKey)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("CONFIG_KEY");

            entity.Property(e => e.OwnerId)
                .HasMaxLength(256)
                .IsUnicode(false);

            entity.Property(e => e.Sortdir)
                .HasMaxLength(4)
                .IsUnicode(false)
                .HasColumnName("SORTDIR")
                .HasDefaultValueSql("('NA')");

            entity.Property(e => e.ConfigValue)
                .HasMaxLength(2048)
                .IsUnicode(false)
                .HasColumnName("CONFIG_VALUE");

            entity.Property(e => e.CreateDate).HasColumnType("datetime");

            entity.Property(e => e.Moddate).HasColumnType("datetime");
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(e => new { e.BookId, e.OwnerId });

            entity.HasIndex(e => e.Title, "idx_Title");

            entity.Property(e => e.OwnerId).HasMaxLength(256);

            entity.Property(e => e.Acquired).HasColumnType("date");

            entity.Property(e => e.Comments).HasMaxLength(1000);

            entity.Property(e => e.CreateDate).HasColumnType("datetime");

            entity.Property(e => e.Description).HasColumnType("ntext");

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

            entity.Property(e => e.ModDate).HasColumnType("datetime");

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

            entity.Property(e => e.Read).HasColumnType("date");

            entity.Property(e => e.ThumbnailUrl)
                .HasMaxLength(1024)
                .IsUnicode(false)
                .HasColumnName("Thumbnail_URL");

            entity.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(255);
        });

        modelBuilder.Entity<BookIdAuthor>(entity =>
        {
            entity.HasNoKey();

            entity.ToView("BookIdAuthor");

            entity.Property(e => e.AuthorName).HasMaxLength(4000);

            entity.Property(e => e.OwnerId).HasMaxLength(256);
        });

        modelBuilder.Entity<BookIdGenre>(entity =>
        {
            entity.HasNoKey();

            entity.ToView("BookIdGenre");

            entity.Property(e => e.Genre)
                .HasMaxLength(8000)
                .IsUnicode(false);

            entity.Property(e => e.OwnerId)
                .IsRequired()
                .HasMaxLength(256);
        });

        modelBuilder.Entity<BookIdList>(entity =>
        {
            entity.HasNoKey();

            entity.ToView("BookIdLists");

            entity.Property(e => e.OwnerId)
                .IsRequired()
                .HasMaxLength(256);
        });

        modelBuilder.Entity<BooksAuthorsLink>(entity =>
        {
            entity.HasKey(e => new { e.BookId, e.AuthorId, e.OwnerId });

            entity.ToTable("BooksAuthorsLink");

            entity.Property(e => e.OwnerId).HasMaxLength(256);

            entity.Property(e => e.CreateDate).HasColumnType("datetime");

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

            entity.Property(e => e.CreateDate).HasColumnType("datetime");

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

            entity.Property(e => e.CreateDate).HasColumnType("datetime");

            entity.Property(e => e.Moddate).HasColumnType("datetime");

            entity.HasOne(d => d.Book)
                .WithMany(p => p.BooksListsLinks)
                .HasForeignKey(d => new { d.BookId, d.OwnerId })
                .HasConstraintName("FK_List_Book");

            entity.HasOne(d => d.List)
                .WithMany(p => p.BooksListsLinks)
                .HasForeignKey(d => new { d.ListId, d.OwnerId })
                .HasConstraintName("FK_Book_List");
        });

        modelBuilder.Entity<Filter>(entity =>
        {
            entity.HasKey(e => new { e.FilterId, e.OwnerId });

            entity.ToTable("FILTERS");

            entity.Property(e => e.OwnerId)
                .HasMaxLength(256)
                .IsUnicode(false);

            entity.Property(e => e.CreateDate).HasColumnType("datetime");

            entity.Property(e => e.Description)
                .IsRequired()
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.Moddate).HasColumnType("datetime");

            entity.Property(e => e.Query)
                .IsRequired()
                .HasMaxLength(2048)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Genre>(entity =>
        {
            entity.HasKey(e => new { e.GenreId, e.OwnerId });

            entity.Property(e => e.OwnerId).HasMaxLength(256);

            entity.Property(e => e.CreateDate).HasColumnType("datetime");

            entity.Property(e => e.GenreName)
                .IsRequired()
                .HasMaxLength(25)
                .IsUnicode(false);

            entity.Property(e => e.Moddate).HasColumnType("datetime");
        });

        modelBuilder.Entity<List>(entity =>
        {
            entity.HasKey(e => new { e.ListId, e.OwnerId });

            entity.Property(e => e.OwnerId).HasMaxLength(256);

            entity.Property(e => e.CreateDate).HasColumnType("datetime");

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

            entity.Property(e => e.Moddate).HasColumnType("datetime");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

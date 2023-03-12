using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Microsoft.EntityFrameworkCore.Metadata;

namespace BIRL.Models;

public class BlankTriggerAddingConvention : IModelFinalizingConvention
{
    public virtual void ProcessModelFinalizing(
        IConventionModelBuilder modelBuilder,
        IConventionContext<IConventionModelBuilder> context)
    {
        foreach (var entityType in modelBuilder.Metadata.GetEntityTypes())
        {
            var table = StoreObjectIdentifier.Create(entityType, StoreObjectType.Table);
            if (table != null
                && entityType.GetDeclaredTriggers().All(t => t.GetDatabaseName(table.Value) == null))
            {
                entityType.Builder.HasTrigger(table.Value.Name + "_Trigger");
            }

            foreach (var fragment in entityType.GetMappingFragments(StoreObjectType.Table))
            {
                if (entityType.GetDeclaredTriggers().All(t => t.GetDatabaseName(fragment.StoreObject) == null))
                {
                    entityType.Builder.HasTrigger(fragment.StoreObject.Name + "_Trigger");
                }
            }
        }
    }
}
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
        configurationBuilder.Conventions.Add(_ => new BlankTriggerAddingConvention());
    }

    public virtual DbSet<BirlBooks> BirlBooks { get; set; }
    public virtual DbSet<BirlBooksByAuthor> BirlBooksByAuthor { get; set; }
    public virtual DbSet<ActivityLog> ActivityLogs { get; set; }
    public virtual DbSet<Author> Authors { get; set; }
    public virtual DbSet<BirlTitlesAndAuthor> BirlTitlesAndAuthors { get; set; }
    public virtual DbSet<Birlconfig> Birlconfigs { get; set; }
    public virtual DbSet<Book> Books { get; set; }
    public virtual DbSet<BooksAuthorsLink> BooksAuthorsLinks { get; set; }
    public virtual DbSet<BooksGenreLink> BooksGenreLinks { get; set; }
    public virtual DbSet<BooksListsLink> BooksListsLinks { get; set; }
    public virtual DbSet<FilterGroups> FilterGroups { get; set; }
    public virtual DbSet<Filters> Filters { get; set; }
    public virtual DbSet<Genre> Genres { get; set; }
    public virtual DbSet<List> Lists { get; set; }
    public virtual DbSet<Sort> Sort { get; set; }


    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
#if DEBUG
        optionsBuilder.EnableSensitiveDataLogging();
#endif
    }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BirlBooks>(entity =>
        {
            entity.HasNoKey();

            entity.ToView("BIRL_Books");

            entity.Property(e => e.Acquired).HasColumnType("date");

            entity.Property(e => e.AuthorName).HasMaxLength(4000);

            entity.Property(e => e.CreateDate).HasColumnType("datetime");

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

            entity.Property(e => e.OwnerId)
                .IsRequired()
                .HasMaxLength(256);

            entity.Property(e => e.Paperback)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();

            entity.Property(e => e.Published)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.Property(e => e.Read).HasColumnType("date");

            entity.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(255);
        });

        modelBuilder.Entity<BirlBooksByAuthor>(entity =>
        {
            entity.HasNoKey();

            entity.ToView("BIRL_Books_By_Author");

            entity.Property(e => e.AuthorName)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(e => e.OwnerId)
                .IsRequired()
                .HasMaxLength(256);
        });

        modelBuilder.Entity<ActivityLog>(entity =>
        {
            entity.ToTable("Activity_Log");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.Property(e => e.Entry)
                .HasMaxLength(2048)
                .IsUnicode(false);

            entity.Property(e => e.LogDate)
                .HasColumnType("datetime")
                .HasColumnName("Log_Date");

            entity.Property(e => e.Moddate).HasColumnType("datetime");

            entity.Property(e => e.Status)
                .HasMaxLength(2048)
                .IsUnicode(false);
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

        modelBuilder.Entity<FilterGroups>(entity =>
        {
            entity.HasKey(e => new { e.GroupId, e.OwnerId });

            entity.Property(e => e.OwnerId).HasMaxLength(256);
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.GroupName)
                .IsRequired()
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ModDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<Filters>(entity =>
        {
            entity.HasKey(e => new { e.FilterId, e.GroupId, e.OwnerId });

            entity.Property(e => e.OwnerId).HasMaxLength(256);
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.Description)
                .IsRequired()
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ModDate).HasColumnType("datetime");
            entity.Property(e => e.Query)
                .IsRequired()
                .IsUnicode(false);

            entity.HasOne(d => d.FilterGroups).WithMany(p => p.Filters)
                .HasForeignKey(d => new { d.GroupId, d.OwnerId })
                .HasConstraintName("FK_Filters_FilterGroups");
        });

        modelBuilder.Entity<Genre>(entity =>
        {
            entity.HasKey(e => new { e.GenreId, e.OwnerId });

            entity.Property(e => e.OwnerId).HasMaxLength(256);

            entity.Property(e => e.CreateDate).HasColumnType("datetime");

            entity.Property(e => e.GenreName)
                .IsRequired()
                .HasMaxLength(35)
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

        modelBuilder.Entity<Sort>(entity =>
        {
            entity.HasKey(e => new { e.SortCol, e.SortDir, e.OwnerId });

            entity.ToTable(tb =>
            {
                tb.HasTrigger("TrgEditSort");
                tb.HasTrigger("TrgInsertSort");
            });

            entity.Property(e => e.SortCol)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.SortDir)
                .HasMaxLength(5)
                .IsUnicode(false);
            entity.Property(e => e.OwnerId).HasMaxLength(256);
            entity.Property(e => e.CreateDate).HasColumnType("datetime");
            entity.Property(e => e.ModDate).HasColumnType("datetime");
            entity.Property(e => e.OrderBy)
                .IsRequired()
                .HasMaxLength(2048)
                .IsUnicode(false);
        });


        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

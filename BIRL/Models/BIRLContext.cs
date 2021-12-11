using Microsoft.EntityFrameworkCore;

namespace BIRL.Models
{
    public partial class BIRLContext : DbContext
    {
        public BIRLContext()
        {
        }

        public BIRLContext(DbContextOptions<BIRLContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Authors> Authors { get; set; }
        public virtual DbSet<BirlAuthorsNumBooks> BirlAuthorsNumBooks { get; set; }
        public virtual DbSet<BirlAuthorsWithoutBooks> BirlAuthorsWithoutBooks { get; set; }
        public virtual DbSet<BirlBooksListsReport> BirlBooksListsReport { get; set; }
        public virtual DbSet<BirlDuplicateIsbnReport> BirlDuplicateIsbnReport { get; set; }
        public virtual DbSet<BirlDuplicateTitles> BirlDuplicateTitles { get; set; }
        public virtual DbSet<BirlLists> BirlLists { get; set; }
        public virtual DbSet<BirlTitlesAndAuthors> BirlTitlesAndAuthors { get; set; }
        public virtual DbSet<Birlconfig> Birlconfig { get; set; }
        public virtual DbSet<BookIdAuthor> BookIdAuthor { get; set; }
        public virtual DbSet<BookIdGenre> BookIdGenre { get; set; }
        public virtual DbSet<BookIdLists> BookIdLists { get; set; }
        public virtual DbSet<Books> Books { get; set; }
        public virtual DbSet<BooksAuthorsLink> BooksAuthorsLink { get; set; }
        public virtual DbSet<BooksGenreLink> BooksGenreLink { get; set; }
        public virtual DbSet<BooksListsLink> BooksListsLink { get; set; }
        public virtual DbSet<Filters> Filters { get; set; }
        public virtual DbSet<Genres> Genres { get; set; }
        public virtual DbSet<Lists> Lists { get; set; }

        //        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //        {
        //            if (!optionsBuilder.IsConfigured)
        //            {
        //#warning To protect potentially sensitive information in your connection string, you should move it out of source code. See http://go.microsoft.com/fwlink/?LinkId=723263 for guidance on storing connection strings.
        //                optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=BIRL;Trusted_Connection=True;");
        //            }
        //        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Authors>(entity =>
            {
                entity.HasKey(e => new { e.AuthorId, e.OwnerId });

                entity.HasIndex(e => new { e.OwnerId, e.Author })
                    .HasDatabaseName("UK_Authors")
                    .IsUnique();

                entity.Property(e => e.OwnerId).HasMaxLength(256);

                entity.Property(e => e.Author)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(e => e.Born)
                    .HasMaxLength(25)
                    .IsUnicode(false);

                entity.Property(e => e.Description).HasColumnType("ntext");

                entity.Property(e => e.Died)
                    .HasMaxLength(25)
                    .IsUnicode(false);

                entity.Property(e => e.Moddate).HasColumnType("datetime");
            });

            modelBuilder.Entity<BirlAuthorsNumBooks>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("BIRL_Authors_NumBooks");

                entity.Property(e => e.Author)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(e => e.OwnerId)
                    .IsRequired()
                    .HasMaxLength(256);

            });

            modelBuilder.Entity<BirlAuthorsWithoutBooks>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("BIRL_Authors_Without_Books");

                entity.Property(e => e.Author)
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

                entity.Property(e => e.Author).HasMaxLength(4000);

                entity.Property(e => e.FirstPublished)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.Have)
                    .HasMaxLength(1)
                    .IsUnicode(false);

                entity.Property(e => e.Read)
                    .HasMaxLength(1)
                    .IsUnicode(false);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(e => e.OwnerId)
                    .IsRequired()
                    .HasMaxLength(256);

            });

            modelBuilder.Entity<BirlDuplicateIsbnReport>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("BIRL_Duplicate_ISBN_Report");

                entity.Property(e => e.Author).HasMaxLength(4000);

                entity.Property(e => e.Isbn)
                    .HasColumnName("ISBN")
                    .HasMaxLength(30)
                    .IsUnicode(false);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(e => e.OwnerId)
                    .IsRequired()
                    .HasMaxLength(256);

            });

            modelBuilder.Entity<BirlDuplicateTitles>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("BIRL_Duplicate_Titles");

                entity.Property(e => e.Acquired).HasColumnType("date");

                entity.Property(e => e.Author).HasMaxLength(4000);

                entity.Property(e => e.Edition)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.FirstPublished)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.Isbn)
                    .HasColumnName("ISBN")
                    .HasMaxLength(30)
                    .IsUnicode(false);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(e => e.OwnerId)
                    .IsRequired()
                    .HasMaxLength(256);

            });

            modelBuilder.Entity<BirlLists>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("BIRL_Lists");

                entity.Property(e => e.Description)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.ListUrl)
                    .HasColumnName("ListURL")
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.OwnerId)
                    .HasColumnName("OwnerId")
                    .HasMaxLength(256)
                    .IsUnicode(false);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(10)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<BirlTitlesAndAuthors>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("BIRL_TitlesAndAuthors");

                entity.Property(e => e.Acquired).HasColumnType("date");

                entity.Property(e => e.Author).HasMaxLength(4000);

                entity.Property(e => e.Comments).HasMaxLength(1000);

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
                    .HasColumnName("ISBN")
                    .HasMaxLength(30)
                    .IsUnicode(false);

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
                    .HasColumnName("Preview_URL")
                    .HasMaxLength(1024)
                    .IsUnicode(false);

                entity.Property(e => e.Published)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.Read).HasColumnType("date");

                entity.Property(e => e.ThumbnailUrl)
                    .HasColumnName("Thumbnail_URL")
                    .HasMaxLength(1024)
                    .IsUnicode(false);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(255);
            });

            modelBuilder.Entity<Birlconfig>(entity =>
            {
                entity.HasKey(e => new { e.Configcategory, e.ConfigKey, e.OwnerId, e.Sortdir });

                entity.ToTable("BIRLCONFIG");

                entity.Property(e => e.Configcategory)
                    .HasColumnName("CONFIGCATEGORY")
                    .HasMaxLength(25)
                    .IsUnicode(false);

                entity.Property(e => e.ConfigKey)
                    .HasColumnName("CONFIG_KEY")
                    .HasMaxLength(25)
                    .IsUnicode(false);

                entity.Property(e => e.OwnerId)
                    .HasColumnName("OwnerId")
                    .HasMaxLength(256)
                    .IsUnicode(false);

                entity.Property(e => e.Sortdir)
                    .HasColumnName("SORTDIR")
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasDefaultValueSql("('NA')");

                entity.Property(e => e.ConfigValue)
                    .HasColumnName("CONFIG_VALUE")
                    .HasMaxLength(2048)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<BookIdAuthor>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("BookIdAuthor");

                entity.Property(e => e.Author).HasMaxLength(4000);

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

            modelBuilder.Entity<BookIdLists>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("BookIdLists");

                entity.Property(e => e.OwnerId)
                    .IsRequired()
                    .HasMaxLength(256);
            });

            modelBuilder.Entity<Books>(entity =>
            {
                entity.HasKey(e => new { e.BookId, e.OwnerId });

                entity.HasIndex(e => e.Title)
                    .HasDatabaseName("idx_Title");

                entity.Property(e => e.OwnerId).HasMaxLength(256);

                entity.Property(e => e.Acquired).HasColumnType("date");

                entity.Property(e => e.Comments).HasMaxLength(1000);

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
                    .HasColumnName("ISBN")
                    .HasMaxLength(30)
                    .IsUnicode(false);

                entity.Property(e => e.Kindle)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.Moddate).HasColumnType("datetime");

                entity.Property(e => e.Nook)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.Paperback)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .IsFixedLength();

                entity.Property(e => e.PreviewUrl)
                    .HasColumnName("Preview_URL")
                    .HasMaxLength(1024)
                    .IsUnicode(false);

                entity.Property(e => e.Published)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.Read).HasColumnType("date");

                entity.Property(e => e.ThumbnailUrl)
                    .HasColumnName("Thumbnail_URL")
                    .HasMaxLength(1024)
                    .IsUnicode(false);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(255);
            });

            modelBuilder.Entity<BooksAuthorsLink>(entity =>
            {
                entity.HasKey(e => new { e.BookId, e.AuthorId, e.OwnerId });

                entity.Property(e => e.OwnerId).HasMaxLength(256);

                entity.Property(e => e.Moddate).HasColumnType("datetime");

                entity.HasOne(d => d.Authors)
                    .WithMany(p => p.BooksAuthorsLink)
                    .HasForeignKey(d => new { d.AuthorId, d.OwnerId })
                    .HasConstraintName("FK_BookAuthor");

                entity.HasOne(d => d.Books)
                    .WithMany(p => p.BooksAuthorsLink)
                    .HasForeignKey(d => new { d.BookId, d.OwnerId })
                    .HasConstraintName("FK_AuthorBook");
            });

            modelBuilder.Entity<BooksGenreLink>(entity =>
            {
                entity.HasKey(e => new { e.BookId, e.GenreId, e.OwnerId });

                entity.Property(e => e.GenreId)
                    .HasMaxLength(25)
                    .IsUnicode(false);

                entity.Property(e => e.OwnerId).HasMaxLength(256);

                entity.Property(e => e.Moddate).HasColumnType("datetime");

                entity.HasOne(d => d.Books)
                    .WithMany(p => p.BooksGenreLink)
                    .HasForeignKey(d => new { d.BookId, d.OwnerId })
                    .HasConstraintName("FK_Genre_Book");

                entity.HasOne(d => d.Genres)
                    .WithMany(p => p.BooksGenreLink)
                    .HasForeignKey(d => new { d.GenreId, d.OwnerId })
                    .HasConstraintName("FK_Book_Genre");
            });

            modelBuilder.Entity<BooksListsLink>(entity =>
            {
                entity.HasKey(e => new { e.BookId, e.ListId, e.OwnerId });

                entity.Property(e => e.ListId)
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.OwnerId).HasMaxLength(256);

                entity.Property(e => e.Moddate).HasColumnType("datetime");

                entity.HasOne(d => d.Books)
                    .WithMany(p => p.BooksListsLink)
                    .HasForeignKey(d => new { d.BookId, d.OwnerId })
                    .HasConstraintName("FK_List_Book");

                entity.HasOne(d => d.Lists)
                    .WithMany(p => p.BooksListsLink)
                    .HasForeignKey(d => new { d.ListId, d.OwnerId })
                    .HasConstraintName("FK_Book_List");
            });

            modelBuilder.Entity<Filters>(entity =>
            {
                entity.HasKey(e => new { e.Description, e.OwnerId });

                entity.ToTable("FILTERS");

                entity.Property(e => e.Description)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.OwnerId)
                    .HasColumnName("OwnerId")
                    .HasMaxLength(256)
                    .IsUnicode(false);

                entity.Property(e => e.Filter)
                    .HasMaxLength(2048)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Genres>(entity =>
            {
                entity.HasKey(e => new { e.Genre, e.OwnerId });

                entity.Property(e => e.Genre)
                    .HasMaxLength(25)
                    .IsUnicode(false);

                entity.Property(e => e.OwnerId).HasMaxLength(256);

                entity.Property(e => e.Moddate).HasColumnType("datetime");
            });

            modelBuilder.Entity<Lists>(entity =>
            {
                entity.HasKey(e => new { e.Name, e.OwnerId });

                entity.Property(e => e.Name)
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.OwnerId).HasMaxLength(256);

                entity.Property(e => e.Description)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.ListUrl)
                    .HasColumnName("ListURL")
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Moddate).HasColumnType("datetime");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}

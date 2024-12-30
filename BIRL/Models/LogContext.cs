namespace BIRL.Models;

public partial class LogContext : DbContext
{
    public LogContext()
    {
    }

    public LogContext(DbContextOptions<LogContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ErrLog> ErrLog { get; set; }
    public virtual DbSet<Logs> Logs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
    }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ErrLog>(entity =>
        {
            entity.ToTable("Err_Log");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("ID");

            entity.Property(e => e.ErrDate)
                .HasColumnType("datetime")
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("Err_Date");

            entity.Property(e => e.ErrDetails)
                .HasMaxLength(2048)
                .IsUnicode(false)
                .HasColumnName("Err_Details");

            entity.Property(e => e.Message)
                .IsRequired()
                .HasMaxLength(2048)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Logs>(entity =>
        {
            entity.HasKey(e => e.LogId);

            entity.HasIndex(e => e.Category, "IX_CategoryAsc");

            entity.HasIndex(e => e.Category, "IX_CategoryDesc").IsDescending();

            entity.HasIndex(e => e.EventId, "IX_EventIdAsc");

            entity.HasIndex(e => e.EventId, "IX_EventIdDesc").IsDescending();

            entity.HasIndex(e => e.LogLevel, "IX_LogLevelAsc");

            entity.HasIndex(e => e.LogLevel, "IX_LogLevelDesc").IsDescending();

            entity.Property(e => e.LogId)
                .ValueGeneratedNever()
                .HasColumnName("Log_Id");
            entity.Property(e => e.Category)
                .IsRequired()
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasDefaultValue("BIRL");
            entity.Property(e => e.EventId).HasColumnName("Event_Id");
            entity.Property(e => e.LogDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Log_Date");
            entity.Property(e => e.LogLevel)
                .IsRequired()
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Log_Level");
            entity.Property(e => e.Message).HasColumnType("text");
            entity.Property(e => e.Source)
                .HasMaxLength(2048)
                .IsUnicode(false)
                .HasDefaultValue("BIRL");
            entity.Property(e => e.Stacktrace).HasColumnType("text");
        });


        OnModelCreatingPartial(modelBuilder);
    }


    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

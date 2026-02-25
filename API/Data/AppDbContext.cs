using API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace API.Data;

public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<AppUser> Users { get; set; }

    public DbSet<Members> Members { get; set; }

    public DbSet<Movies> Movies { get; set; }

    public DbSet<Genres> Genres { get; set; }

    public DbSet<Directors> Directors { get; set; }

    public DbSet<MemberLike> MemberLikes { get; set; }

    public DbSet<CodeValues> CodeValues { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        //Create Index 
        modelBuilder.Entity<Movies>()
            .HasIndex(m => m.MovieTitle)
            .IsUnique();

        modelBuilder.Entity<Genres>()
            .HasIndex(m => m.GenreName)
            .IsUnique();

        // One-to-one relationship
        modelBuilder.Entity<AppUser>()
            .HasOne(u => u.UserAccountStatusCodeValue) // User has one User status
            .WithMany()
            .HasForeignKey(u => u.UserAccountStatusCodeValueId);

        modelBuilder.Entity<MemberLike>()
            .HasKey(ml => new { ml.SourceMemberId, ml.TargetMovieId });

        modelBuilder.Entity<MemberLike>()
            .HasOne(ml => ml.SourceMember)
            .WithMany(m => m.LikedMovies)
            .HasForeignKey(ml => ml.SourceMemberId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<MemberLike>()
            .HasOne(ml => ml.TargetMovie)
            .WithMany(m => m.LikedByMembers)
            .HasForeignKey(ml => ml.TargetMovieId)
            .OnDelete(DeleteBehavior.Cascade);

        // One-to-many relationship
        modelBuilder.Entity<Movies>()
            .HasOne(m => m.Genres)
            .WithMany()
            .HasForeignKey(m => m.GenreId);

        

        var dateTimeConverter = new ValueConverter<DateTime, DateTime>(
            v => v.ToUniversalTime(),
            v => DateTime.SpecifyKind(v, DateTimeKind.Utc)
        );

        var nullableDateTimeConverter = new ValueConverter<DateTime?, DateTime?>(
            v => v.HasValue ? v.Value.ToUniversalTime() : null,
            v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : null
        ); 

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entityType.GetProperties())
            {
                if (property.ClrType == typeof(DateTime))
                {
                    property.SetValueConverter(dateTimeConverter);
                }
                else if (property.ClrType == typeof(DateTime?))
                {
                    property.SetValueConverter(nullableDateTimeConverter);
                }
                // else if (property.ClrType == typeof(DateOnly))
                // {
                //     property.SetValueConverter(dateTimeConverter);
                // }
            }
        }
    }
}
using BoardGamesMini.Data;
using BoardGamesMini.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;

namespace BoardGamesMini.Data.Migrations;

[DbContext(typeof(BoardGamesDbContext))]
partial class BoardGamesDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasAnnotation("ProductVersion", "10.0.13")
            .HasAnnotation("Relational:MaxIdentifierLength", 128);

        SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

        modelBuilder.Entity<Category>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedOnAdd().HasColumnType("int");
            entity.Property(e => e.Name).IsRequired().HasMaxLength(50).HasColumnType("nvarchar(50)");
            entity.Property(e => e.Description).IsRequired().HasMaxLength(300).HasColumnType("nvarchar(300)");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Name).IsUnique();
            entity.ToTable("Categories");
        });

        modelBuilder.Entity<Publisher>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedOnAdd().HasColumnType("int");
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100).HasColumnType("nvarchar(100)");
            entity.Property(e => e.Country).IsRequired().HasMaxLength(60).HasColumnType("nvarchar(60)");
            entity.Property(e => e.Website).IsRequired().HasMaxLength(200).HasColumnType("nvarchar(200)");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Name).IsUnique();
            entity.ToTable("Publishers");
        });

        modelBuilder.Entity<BoardGame>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedOnAdd().HasColumnType("int");
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100).HasColumnType("nvarchar(100)");
            entity.Property(e => e.Description).IsRequired().HasMaxLength(1000).HasColumnType("nvarchar(1000)");
            entity.Property(e => e.MinPlayers).HasColumnType("int");
            entity.Property(e => e.MaxPlayers).HasColumnType("int");
            entity.Property(e => e.CategoryId).HasColumnType("int");
            entity.Property(e => e.PublisherId).HasColumnType("int");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.CategoryId);
            entity.HasIndex(e => e.PublisherId);
            entity.ToTable("BoardGames");
            entity.HasOne(e => e.Category).WithMany(e => e.BoardGames).HasForeignKey(e => e.CategoryId).OnDelete(DeleteBehavior.Restrict).IsRequired();
            entity.HasOne(e => e.Publisher).WithMany(e => e.BoardGames).HasForeignKey(e => e.PublisherId).OnDelete(DeleteBehavior.Restrict).IsRequired();
        });
    }
}

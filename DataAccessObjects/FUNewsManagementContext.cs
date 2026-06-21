using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessObjects;

public class FUNewsManagementContext : DbContext
{
    public FUNewsManagementContext(DbContextOptions<FUNewsManagementContext> options) : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<SystemAccount> SystemAccounts => Set<SystemAccount>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<NewsArticle> NewsArticles => Set<NewsArticle>();
    public DbSet<NewsTag> NewsTags => Set<NewsTag>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.CategoryID);

            entity.Property(e => e.CategoryID).HasColumnName("CategoryID");
            entity.Property(e => e.CategoryName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.CategoryDesciption).IsRequired().HasMaxLength(250);
            entity.Property(e => e.ParentCategoryID).HasColumnName("ParentCategoryID");

            entity.HasOne(e => e.ParentCategory)
                .WithMany(e => e.ChildCategories)
                .HasForeignKey(e => e.ParentCategoryID)
                .HasConstraintName("FK_Category_Category");
        });

        modelBuilder.Entity<SystemAccount>(entity =>
        {
            entity.HasKey(e => e.AccountID);
            entity.Property(e => e.AccountID).HasColumnName("AccountID").ValueGeneratedNever();
            entity.Property(e => e.AccountName).HasMaxLength(100);
            entity.Property(e => e.AccountEmail).HasMaxLength(70);
            entity.Property(e => e.AccountPassword).HasMaxLength(70);
        });

        modelBuilder.Entity<Tag>(entity =>
        {
            entity.HasKey(e => e.TagID);
            entity.Property(e => e.TagID).HasColumnName("TagID").ValueGeneratedNever();
            entity.Property(e => e.TagName).HasMaxLength(50);
            entity.Property(e => e.Note).HasMaxLength(400);
        });

        modelBuilder.Entity<NewsArticle>(entity =>
        {
            entity.HasKey(e => e.NewsArticleID);
            entity.Property(e => e.NewsArticleID).HasColumnName("NewsArticleID").HasMaxLength(20);
            entity.Property(e => e.NewsTitle).HasMaxLength(400);
            entity.Property(e => e.Headline).IsRequired().HasMaxLength(150);
            entity.Property(e => e.NewsContent).HasMaxLength(4000);
            entity.Property(e => e.NewsSource).HasMaxLength(400);
            entity.Property(e => e.CategoryID).HasColumnName("CategoryID");
            entity.Property(e => e.CreatedByID).HasColumnName("CreatedByID");
            entity.Property(e => e.UpdatedByID).HasColumnName("UpdatedByID");

            entity.HasOne(e => e.Category)
                .WithMany(c => c.NewsArticles)
                .HasForeignKey(e => e.CategoryID)
                .HasConstraintName("FK_NewsArticle_Category")
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.CreatedBy)
                .WithMany(a => a.CreatedNewsArticles)
                .HasForeignKey(e => e.CreatedByID)
                .HasConstraintName("FK_NewsArticle_SystemAccount")
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<NewsTag>(entity =>
        {
            entity.HasKey(e => new { e.NewsArticleID, e.TagID });

            entity.Property(e => e.NewsArticleID).HasColumnName("NewsArticleID").HasMaxLength(20);
            entity.Property(e => e.TagID).HasColumnName("TagID");

            entity.HasOne(e => e.NewsArticle)
                .WithMany(a => a.NewsTags)
                .HasForeignKey(e => e.NewsArticleID)
                .HasConstraintName("FK_NewsTag_NewsArticle");

            entity.HasOne(e => e.Tag)
                .WithMany(t => t.NewsTags)

                .HasForeignKey(e => e.TagID)
                .HasConstraintName("FK_NewsTag_Tag");
        });
    }
}



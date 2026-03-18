using Api.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Api.Infrastructure.Ef;

public class AppDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
{
    public AppDbContext(DbContextOptions options) : base(options) { }

    public DbSet<ApplicationUser> Users { get; set; }
    public DbSet<CaseStudy> CaseStudies { get; set; }
    public DbSet<CaseStudyTag> CaseStudyTags { get; set; }
    public DbSet<ProjectLink> ProjectLinks { get; set; }
    public DbSet<Tag> Tags { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        modelBuilder.Entity<CaseStudy>(builder =>
        {
            
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Title)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Description)
                .HasMaxLength(500);

            builder.Property(x => x.Content)
                .HasColumnType("jsonb");

            builder.HasOne(x => x.User)
                .WithMany(x => x.CaseStudies)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.ProjectLinks)
                .WithOne(x => x.CaseStudy)
                .HasForeignKey(x => x.CaseStudyId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CaseStudyTag>(builder =>
        {
            builder.HasKey(x => new { x.CaseStudyId, x.TagId });

            builder.HasOne(x => x.CaseStudy)
                .WithMany(x => x.CaseStudyTags)
                .HasForeignKey(x => x.CaseStudyId);

            builder.HasOne(x => x.Tag)
                .WithMany(x => x.CaseStudyTags)
                .HasForeignKey(x => x.TagId);
        });

        modelBuilder.Entity<Tag>(builder =>
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasIndex(x => x.Name)
                .IsUnique();
        });

        modelBuilder.Entity<ProjectLink>(builder =>
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Label)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.Url)
                .IsRequired()
                .HasMaxLength(500);
            
            builder.Property(x => x.Order)
                .IsRequired();
        });
    }
}
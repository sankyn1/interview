using Interview.Domain.Entities;
using Interview.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Interview.Infrastructure.Persistence;

public class InterviewDbContext :
    IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public InterviewDbContext(DbContextOptions<InterviewDbContext> options) : base(options) { }

    public DbSet<Question> Questions => Set<Question>();
    public DbSet<AiProvider> AiProviders => Set<AiProvider>();
    public DbSet<AiUsage> AiUsages => Set<AiUsage>();
    public DbSet<Recording> Recordings => Set<Recording>();

    public DbSet<Interview.Domain.Entities.Interview> Interviews => Set<Interview.Domain.Entities.Interview>();
    public DbSet<InterviewParticipant> InterviewParticipants => Set<InterviewParticipant>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder); // Identity tables

        modelBuilder.Entity<Interview.Domain.Entities.Interview>(b =>
        {
            b.ToTable("interviews");
            b.HasKey(x => x.Id);
            b.Property(x => x.Title).HasMaxLength(200).IsRequired();
            b.Property(x => x.CandidateName).HasMaxLength(150);
            b.Property(x => x.CandidateEmail).HasMaxLength(200);
            b.Property(x => x.TechnologiesCsv).HasMaxLength(400);
            b.Property(x => x.Status).HasConversion<int>().IsRequired();
            b.HasMany(x => x.Participants).WithOne(p => p.Interview).HasForeignKey(p => p.InterviewId);
            b.HasIndex(x => x.StartsUtc);
        });

        modelBuilder.Entity<InterviewParticipant>(b =>
        {
            b.ToTable("interview_participants");
            b.HasKey(x => x.Id);
            b.Property(x => x.Role).HasConversion<int>().IsRequired();
            b.Property(x => x.DisplayName).HasMaxLength(150);
            b.Property(x => x.Email).HasMaxLength(200);
        });

        modelBuilder.Entity<Recording>(b =>
        {
            b.ToTable("recordings");
            b.HasKey(x => x.Id);
            b.Property(x => x.Type).HasConversion<int>().IsRequired();
            b.Property(x => x.TranscriptionStatus).HasConversion<int>().IsRequired();
            b.Property(x => x.FilePath).HasMaxLength(500).IsRequired();
            b.Property(x => x.ContentType).HasMaxLength(120).IsRequired();
            b.Property(x => x.SizeBytes).IsRequired();
        });

        modelBuilder.Entity<AiUsage>(b =>
        {
            b.ToTable("ai_usage");
            b.HasKey(x => x.Id);
            b.HasIndex(x => new { x.UserId, x.ProviderId, x.Day }).IsUnique();
            b.Property(x => x.Day).HasColumnType("date");
        });

        modelBuilder.Entity<AiProvider>(b =>
        {
            b.ToTable("ai_providers");
            b.HasKey(x => x.Id);
            b.Property(x => x.Name).HasMaxLength(80).IsRequired();
            b.Property(x => x.Model).HasMaxLength(120).IsRequired();
            b.Property(x => x.ApiKeyEncrypted).IsRequired();
            b.Property(x => x.Kind).HasConversion<int>().IsRequired();
        });

        modelBuilder.Entity<Question>(b =>
        {
            b.ToTable("questions");
            b.HasKey(q => q.Id);
            b.Property(q => q.Technology).HasMaxLength(100).IsRequired();
            b.Property(q => q.Text).HasMaxLength(4000).IsRequired();
            b.Property(q => q.Answer).HasMaxLength(8000).IsRequired();
            b.Property(q => q.IsActive).HasDefaultValue(true);
            b.Property(q => q.CreatedUtc).HasDefaultValueSql("NOW()");
            b.Property(q => q.Difficulty).HasConversion<int>();

            b.HasData(new Question
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Technology = ".NET",
                Difficulty = Difficulty.Easy,
                Text = "What is dependency injection in ASP.NET Core?",
                Answer = "A pattern where dependencies are provided via constructors/containers.",
                IsActive = true,
                CreatedUtc = DateTime.UtcNow
            });
        });
    }
}

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PcmBackend.Core.Entities;

namespace PcmBackend.Infrastructure.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // DbSets with 378_ prefix (last 3 digits of MSSV: 1771020378)
    public DbSet<Member> Members { get; set; } = null!;
    public DbSet<WalletTransaction> WalletTransactions { get; set; } = null!;
    public DbSet<Court> Courts { get; set; } = null!;
    public DbSet<Booking> Bookings { get; set; } = null!;
    public DbSet<Tournament> Tournaments { get; set; } = null!;
    public DbSet<TournamentParticipant> TournamentParticipants { get; set; } = null!;
    public DbSet<Match> Matches { get; set; } = null!;
    public DbSet<News> News { get; set; } = null!;
    public DbSet<Notification> Notifications { get; set; } = null!;
    public DbSet<Challenge> Challenges { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure table names with 378_ prefix
        modelBuilder.Entity<Member>().ToTable("378_Members");
        modelBuilder.Entity<WalletTransaction>().ToTable("378_WalletTransactions");
        modelBuilder.Entity<Court>().ToTable("378_Courts");
        modelBuilder.Entity<Booking>().ToTable("378_Bookings");
        modelBuilder.Entity<Tournament>().ToTable("378_Tournaments");
        modelBuilder.Entity<TournamentParticipant>().ToTable("378_TournamentParticipants");
        modelBuilder.Entity<Match>().ToTable("378_Matches");
        modelBuilder.Entity<News>().ToTable("378_News");
        modelBuilder.Entity<Notification>().ToTable("378_Notifications");

        // Configure Member
        modelBuilder.Entity<Member>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.User)
                .WithOne(u => u.Member)
                .HasForeignKey<Member>(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.Property(e => e.WalletBalance)
                .HasColumnType("decimal(18,2)");
            entity.Property(e => e.TotalSpent)
                .HasColumnType("decimal(18,2)");
        });

        // Configure WalletTransaction
        modelBuilder.Entity<WalletTransaction>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Member)
                .WithMany(m => m.Transactions)
                .HasForeignKey(e => e.MemberId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.Property(e => e.Amount)
                .HasColumnType("decimal(18,2)");
        });

        // Configure Court
        modelBuilder.Entity<Court>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.PricePerHour)
                .HasColumnType("decimal(18,2)");
        });

        // Configure Booking
        modelBuilder.Entity<Booking>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Court)
                .WithMany(c => c.Bookings)
                .HasForeignKey(e => e.CourtId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Member)
                .WithMany(m => m.Bookings)
                .HasForeignKey(e => e.MemberId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.Property(e => e.TotalPrice)
                .HasColumnType("decimal(18,2)");
        });

        // Configure Tournament
        modelBuilder.Entity<Tournament>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.EntryFee)
                .HasColumnType("decimal(18,2)");
            entity.Property(e => e.PrizePool)
                .HasColumnType("decimal(18,2)");
        });

        // Configure TournamentParticipant
        modelBuilder.Entity<TournamentParticipant>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Tournament)
                .WithMany(t => t.Participants)
                .HasForeignKey(e => e.TournamentId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Member)
                .WithMany(m => m.TournamentParticipations)
                .HasForeignKey(e => e.MemberId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure Match
        modelBuilder.Entity<Match>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Tournament)
                .WithMany(t => t.Matches)
                .HasForeignKey(e => e.TournamentId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // Configure News
        modelBuilder.Entity<News>(entity =>
        {
            entity.HasKey(e => e.Id);
        });

        // Configure Notification
        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.Id);
        });

        // Configure Challenge
        modelBuilder.Entity<Challenge>(entity =>
        {
            entity.ToTable("378_Challenges");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.WagerAmount).HasColumnType("decimal(18,2)");
            
            entity.HasOne(e => e.Challenger)
                .WithMany()
                .HasForeignKey(e => e.ChallengerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Opponent)
                .WithMany()
                .HasForeignKey(e => e.OpponentId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}

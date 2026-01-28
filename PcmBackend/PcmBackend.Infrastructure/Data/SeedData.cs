using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PcmBackend.Core.Entities;
using PcmBackend.Core.Enums;

namespace PcmBackend.Infrastructure.Data;

public class SeedData
{
    public static async Task Initialize(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<SeedData>>();

        try
        {
            // Ensure database is created
            await context.Database.MigrateAsync();

            // Seed Roles
            if (!await roleManager.RoleExistsAsync("Admin"))
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            
            if (!await roleManager.RoleExistsAsync("Treasurer"))
                await roleManager.CreateAsync(new IdentityRole("Treasurer"));
            
            if (!await roleManager.RoleExistsAsync("Referee"))
                await roleManager.CreateAsync(new IdentityRole("Referee"));
            
            if (!await roleManager.RoleExistsAsync("Member"))
                await roleManager.CreateAsync(new IdentityRole("Member"));

            // Seed Admin
            await SeedUser(userManager, context, "admin@pcm.com", "Admin@123", "Admin PCM", "Admin", 0, 10000000m, MemberTier.Diamond);
            await SeedUser(userManager, context, "admin2@pcm.com", "Admin@123", "Admin PCM 2", "Admin", 0, 10000000m, MemberTier.Diamond);
            
            // Seed Treasurer
            await SeedUser(userManager, context, "treasurer@pcm.com", "Treasurer@123", "Thủ Quỹ", "Treasurer", 0, 5000000m, MemberTier.Gold);
            
            // Seed Referee
            await SeedUser(userManager, context, "referee@pcm.com", "Referee@123", "Trọng Tài", "Referee", 0, 3000000m, MemberTier.Silver);

            // Seed 20 Members
            var memberNames = new[]
            {
                "Nguyễn Văn An", "Trần Thị Bình", "Lê Văn Cường", "Phạm Thị Dung",
                "Hoàng Văn Em", "Vũ Thị Phượng", "Đỗ Văn Giang", "Bùi Thị Hoa",
                "Ngô Văn Inh", "Dương Thị Kiều", "Lý Văn Long", "Mai Thị Mai",
                "Phan Văn Nam", "Chu Thị Oanh", "Tô Văn Phúc", "Đinh Thị Quỳnh",
                "Võ Văn Rồng", "Trương Thị Sương", "Huỳnh Văn Tài", "Lâm Duy Khanh"
            };

            var random = new Random(123); // Fixed seed for reproducible data
            for (int i = 0; i < memberNames.Length; i++)
            {
                var email = $"member{i + 1}@pcm.com";
                var balance = random.Next(2000000, 10000001);
                var rank = random.NextDouble() * 5 + 2; // DUPR 2.0 - 7.0
                var tier = balance switch
                {
                    >= 8000000 => MemberTier.Diamond,
                    >= 5000000 => MemberTier.Gold,
                    >= 3000000 => MemberTier.Silver,
                    _ => MemberTier.Standard
                };

                await SeedUser(userManager, context, email, "Member@123", memberNames[i], "Member", rank, balance, tier);
            }

            // Seed Courts
            if (!await context.Courts.AnyAsync())
            {
                var courts = new[]
                {
                    new Court { Name = "Sân 1", IsActive = true, Description = "Sân chính - VIP", PricePerHour = 200000m },
                    new Court { Name = "Sân 2", IsActive = true, Description = "Sân phụ - Tiêu chuẩn", PricePerHour = 150000m },
                    new Court { Name = "Sân 3", IsActive = true, Description = "Sân tập luyện", PricePerHour = 100000m },
                    new Court { Name = "Sân 4", IsActive = true, Description = "Sân ngoài trời", PricePerHour = 120000m }
                };

                await context.Courts.AddRangeAsync(courts);
                await context.SaveChangesAsync();
                logger.LogInformation("Seeded 4 courts");
            }

            // Seed Tournaments
            if (!await context.Tournaments.AnyAsync())
            {
                var tournaments = new[]
                {
                    new Tournament
                    {
                        Name = "Spring Championship 2026",
                        StartDate = new DateTime(2026, 1, 05),
                        EndDate = new DateTime(2026, 1, 10),
                        Format = TournamentFormat.Knockout,
                        EntryFee = 400000m,
                        PrizePool = 8000000m,
                        Status = TournamentStatus.Finished,
                        CreatedAt = DateTime.Now.AddDays(-30)
                    },
                    new Tournament
                    {
                        Name = "Summer Open 2026",
                        StartDate = new DateTime(2026, 1, 15),
                        EndDate = new DateTime(2026, 1, 20),
                        Format = TournamentFormat.Knockout,
                        EntryFee = 500000m,
                        PrizePool = 10000000m,
                        Status = TournamentStatus.Finished,
                        CreatedAt = DateTime.Now.AddDays(-15)
                    },
                    new Tournament
                    {
                        Name = "Winter Cup 2026",
                        StartDate = new DateTime(2026, 2, 10),
                        EndDate = new DateTime(2026, 2, 15),
                        Format = TournamentFormat.RoundRobin,
                        EntryFee = 300000m,
                        PrizePool = 5000000m,
                        Status = TournamentStatus.Registering,
                        CreatedAt = DateTime.Now.AddDays(-3)
                    },
                    new Tournament
                    {
                        Name = "Pro League Season 1",
                        StartDate = new DateTime(2026, 2, 01),
                        EndDate = new DateTime(2026, 2, 28),
                        Format = TournamentFormat.RoundRobin,
                        EntryFee = 1000000m,
                        PrizePool = 50000000m,
                        Status = TournamentStatus.Ongoing,
                        CreatedAt = DateTime.Now.AddDays(-10)
                    },
                    new Tournament
                    {
                        Name = "Weekend Friendly Series",
                        StartDate = new DateTime(2026, 2, 10),
                        EndDate = new DateTime(2026, 2, 12),
                        Format = TournamentFormat.RoundRobin,
                        EntryFee = 100000m,
                        PrizePool = 1000000m,
                        Status = TournamentStatus.Ongoing,
                        CreatedAt = DateTime.Now.AddDays(-5)
                    },
                     new Tournament
                    {
                        Name = "Amateur Friendly 2026",
                        StartDate = new DateTime(2026, 3, 05),
                        EndDate = new DateTime(2026, 3, 07),
                        Format = TournamentFormat.RoundRobin,
                        EntryFee = 200000m,
                        PrizePool = 2000000m,
                        Status = TournamentStatus.Registering,
                        CreatedAt = DateTime.Now.AddDays(-1)
                    },
                    new Tournament
                    {
                        Name = "Grand Slam 2026",
                        StartDate = new DateTime(2026, 4, 15),
                        EndDate = new DateTime(2026, 4, 25),
                        Format = TournamentFormat.Knockout,
                        EntryFee = 2000000m,
                        PrizePool = 100000000m,
                        Status = TournamentStatus.Registering,
                        CreatedAt = DateTime.Now.AddDays(-1)
                    }
                };

                await context.Tournaments.AddRangeAsync(tournaments);
                await context.SaveChangesAsync();
                logger.LogInformation("Seeded 2 tournaments");
            }

            // Seed News
            if (!await context.News.AnyAsync())
            {
                var news = new[]
                {
                    new News
                    {
                        Title = "Chào mừng đến với CLB Vợt Thủ Phố Núi!",
                        Content = "CLB chúng tôi hoạt động theo tinh thần 'Vui - Khỏe - Có Thưởng'. Hãy tham gia ngay!",
                        IsPinned = true,
                        CreatedDate = DateTime.Now.AddDays(-30)
                    },
                    new News
                    {
                        Title = "Thông báo mở đăng ký Winter Cup 2026",
                        Content = "Giải đấu Winter Cup 2026 đang mở đăng ký. Entry fee 300k, Prize pool 5 triệu!",
                        IsPinned = true,
                        CreatedDate = DateTime.Now.AddDays(-3)
                    }
                };

                await context.News.AddRangeAsync(news);
                await context.SaveChangesAsync();
                logger.LogInformation("Seeded news");
            }

            logger.LogInformation("Database seeding completed successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while seeding the database");
            throw;
        }
    }

    private static async Task SeedUser(
        UserManager<ApplicationUser> userManager,
        ApplicationDbContext context,
        string email,
        string password,
        string fullName,
        string role,
        double rankLevel,
        decimal walletBalance,
        MemberTier tier)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user == null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(user, password);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(user, role);

                var member = new Member
                {
                    UserId = user.Id,
                    FullName = fullName,
                    JoinDate = DateTime.Now.AddDays(-Random.Shared.Next(30, 365)),
                    RankLevel = rankLevel,
                    IsActive = true,
                    WalletBalance = walletBalance,
                    Tier = tier,
                    TotalSpent = 0
                };

                context.Members.Add(member);
                await context.SaveChangesAsync();
            }
        }
    }
}

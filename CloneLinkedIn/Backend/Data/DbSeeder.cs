using CloneLinkedIn.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CloneLinkedIn.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            await context.Database.MigrateAsync();

            if (!await context.Users.AnyAsync())
            {
                var helpUser = new ApplicationUser
                {
                    UserName = "howtodoit102030@gmail.com",
                    Email = "howtodoit102030@gmail.com",
                    EmailConfirmed = true,
                    FirstName = "Help",
                    LastName = "Gmail",
                    Headline = "Fullstack Web Developer",
                    Location = "Odesa, Odesa Oblast, Ukraine",
                    Industry = "Software Development",
                    About = "Building modern web applications with ASP.NET Core and Tailwind CSS.",
                    IsStudent = false,
                    UniversityOrCompany = "IT Step Academy",
                    AvatarUrl = "https://ui-avatars.com/api/?name=Help+Gmail&background=0A66C2&color=fff&size=256",
                    BannerUrl = "",
                    ProfileSlug = "help-gmail-2a59243ab",
                    IsOpenToWork = true
                };

                var danielUser = new ApplicationUser
                {
                    UserName = "daniil.vladyko@gmail.com",
                    Email = "daniil.vladyko@gmail.com",
                    EmailConfirmed = true,
                    FirstName = "Daneil",
                    LastName = "Vladyko",
                    Headline = "Student at IT STEP Computer Academy",
                    Location = "Odesa, Odesa Oblast, Ukraine",
                    Industry = "Information Technology",
                    About = "Fullstack Web Developer student passionate about .NET and scalable architecture.",
                    IsStudent = true,
                    UniversityOrCompany = "IT STEP Computer Academy",
                    Specialty = "Fullstack Web Developer",
                    StartYear = 2024,
                    AvatarUrl = "https://ui-avatars.com/api/?name=Daneil+Vladyko&background=057642&color=fff&size=256",
                    BannerUrl = "",
                    ProfileSlug = "daneil-vladyko-10482b",
                    IsOpenToWork = true
                };

                var systemTeam = new ApplicationUser
                {
                    UserName = "team@linkedin.com",
                    Email = "team@linkedin.com",
                    EmailConfirmed = true,
                    FirstName = "The LinkedIn",
                    LastName = "Team",
                    Headline = "Product Team at LinkedIn",
                    Location = "Sunnyvale, California, United States",
                    AvatarUrl = "https://ui-avatars.com/api/?name=in&background=0A66C2&color=fff&size=256&bold=true",
                    ProfileSlug = "linkedin-team"
                };

                var oksana = new ApplicationUser
                {
                    UserName = "oksana.baranovska@example.com",
                    Email = "oksana.baranovska@example.com",
                    EmailConfirmed = true,
                    FirstName = "Oksana",
                    LastName = "Baranovska",
                    Headline = "Marketing Specialist at WorkTime",
                    Location = "Kyiv, Ukraine",
                    AvatarUrl = "https://ui-avatars.com/api/?name=Oksana+Baranovska&background=475569&color=fff&size=256",
                    ProfileSlug = "oksana-baranovska"
                };

                var daria = new ApplicationUser
                {
                    UserName = "daria.noha@example.com",
                    Email = "daria.noha@example.com",
                    EmailConfirmed = true,
                    FirstName = "Daria",
                    LastName = "Noha",
                    Headline = "Business Development Manager",
                    Location = "Lviv, Ukraine",
                    AvatarUrl = "https://ui-avatars.com/api/?name=Daria+Noha&background=0F766E&color=fff&size=256",
                    ProfileSlug = "daria-noha"
                };

                var yuliia = new ApplicationUser
                {
                    UserName = "yuliia.demchuk@example.com",
                    Email = "yuliia.demchuk@example.com",
                    EmailConfirmed = true,
                    FirstName = "Yuliia",
                    LastName = "Demchuk",
                    Headline = "S.I.S.T.E.R.S. | Immigration & Relocation Specialist",
                    Location = "Odesa, Ukraine",
                    AvatarUrl = "https://ui-avatars.com/api/?name=Yuliia+Demchuk&background=1D4ED8&color=fff&size=256",
                    ProfileSlug = "yuliia-demchuk"
                };

                await userManager.CreateAsync(helpUser, "Password123!");
                await userManager.CreateAsync(danielUser, "Password123!");
                await userManager.CreateAsync(systemTeam, "Password123!");
                await userManager.CreateAsync(oksana, "Password123!");
                await userManager.CreateAsync(daria, "Password123!");
                await userManager.CreateAsync(yuliia, "Password123!");

                context.Posts.AddRange(
                    new Post
                    {
                        AuthorId = oksana.Id,
                        Content = "Excited to share that our marketing team at WorkTime just launched a new global remote productivity report! What tools help your team stay aligned across time zones?",
                        CreatedAt = DateTime.UtcNow.AddHours(-3)
                    },
                    new Post
                    {
                        AuthorId = daria.Id,
                        Content = "Networking is not about collecting contacts — it is about planting seeds of mutual value. Grateful to everyone who joined our tech meetup in Lviv this week!",
                        CreatedAt = DateTime.UtcNow.AddHours(-7)
                    },
                    new Post
                    {
                        AuthorId = yuliia.Id,
                        Content = "Hiring tip for 2026: Clear communication and ownership mindset matter just as much as your tech stack. Keep building real projects and sharing your progress.",
                        CreatedAt = DateTime.UtcNow.AddDays(-1)
                    }
                );

                context.ChatMessages.Add(new ChatMessage
                {
                    SenderId = systemTeam.Id,
                    ReceiverId = helpUser.Id,
                    Text = "Welcome to LinkedIn! Here are 3 quick ways to get started: complete your education and work experience, update your job preferences, and connect with colleagues in your industry.",
                    IsRead = false,
                    IsSystem = true,
                    SentAt = DateTime.UtcNow.AddDays(-2)
                });

                context.Notifications.AddRange(
                    new Notification
                    {
                        UserId = helpUser.Id,
                        ActorName = "robota.ua",
                        ActorAvatarUrl = "https://ui-avatars.com/api/?name=R&background=EF4444&color=fff&size=128&bold=true",
                        Category = "All",
                        Text = "Learn more about robota.ua and discover other organizations you may be interested in following.",
                        LinkUrl = "/Network",
                        IsRead = false,
                        CreatedAt = DateTime.UtcNow.AddDays(-2)
                    },
                    new Notification
                    {
                        UserId = helpUser.Id,
                        ActorName = "Work.ua",
                        ActorAvatarUrl = "https://ui-avatars.com/api/?name=W&background=0284C7&color=fff&size=128&bold=true",
                        Category = "Jobs",
                        Text = "New Junior & Middle .NET Developer roles match your profile preferences at Work.ua.",
                        LinkUrl = "/Jobs",
                        IsRead = false,
                        CreatedAt = DateTime.UtcNow.AddDays(-5)
                    },
                    new Notification
                    {
                        UserId = helpUser.Id,
                        ActorName = "Oksana Baranovska",
                        ActorAvatarUrl = oksana.AvatarUrl,
                        Category = "Posts",
                        Text = "Oksana Baranovska shared a new update in your network feed.",
                        LinkUrl = "/Feed",
                        IsRead = true,
                        CreatedAt = DateTime.UtcNow.AddDays(-7)
                    }
                );

                await context.SaveChangesAsync();
            }

            if (!await context.Companies.AnyAsync())
            {
                context.Companies.AddRange(
                    new Company
                    {
                        Name = "robota.ua",
                        Industry = "Staffing and Recruiting",
                        Tagline = "Leading job search platform in Ukraine",
                        LogoUrl = "https://ui-avatars.com/api/?name=R&background=EF4444&color=fff&size=128&bold=true",
                        FollowersCount = 48210
                    },
                    new Company
                    {
                        Name = "Work.ua",
                        Industry = "Human Resources Services",
                        Tagline = "Job search website #1 in Ukraine",
                        LogoUrl = "https://ui-avatars.com/api/?name=W&background=0284C7&color=fff&size=128&bold=true",
                        FollowersCount = 61400
                    },
                    new Company
                    {
                        Name = "Forbes Ukraine",
                        Industry = "Media Production",
                        Tagline = "Official page of Forbes Ukraine editorial team",
                        LogoUrl = "https://ui-avatars.com/api/?name=F&background=111827&color=fff&size=128&bold=true",
                        FollowersCount = 92300
                    },
                    new Company
                    {
                        Name = "IT STEP Academy",
                        Industry = "Higher Education",
                        Tagline = "International IT education academy",
                        LogoUrl = "https://ui-avatars.com/api/?name=IT&background=1D4ED8&color=fff&size=128&bold=true",
                        FollowersCount = 7978
                    },
                    new Company
                    {
                        Name = "Ajax Systems",
                        Industry = "Security and Investigations",
                        Tagline = "European manufacturer of professional security systems",
                        LogoUrl = "https://ui-avatars.com/api/?name=AJAX&background=000000&color=fff&size=128&bold=true",
                        FollowersCount = 102558
                    },
                    new Company
                    {
                        Name = "monobank",
                        Industry = "Financial Services",
                        Tagline = "Mobile-first banking experience",
                        LogoUrl = "https://ui-avatars.com/api/?name=mono&background=18181B&color=fff&size=128&bold=true",
                        FollowersCount = 66814
                    }
                );

                await context.SaveChangesAsync();
            }

            if (!await context.JobPostings.AnyAsync())
            {
                context.JobPostings.AddRange(
                    new JobPosting
                    {
                        Title = "Junior ASP.NET Core Developer",
                        CompanyName = "Ajax Systems",
                        CompanyLogoUrl = "https://ui-avatars.com/api/?name=AJAX&background=000000&color=fff&size=128&bold=true",
                        Location = "Kyiv, Ukraine",
                        WorkType = "Hybrid",
                        Description = "Build high-load backend microservices with .NET, EF Core, and clean architecture.",
                        PostedAt = DateTime.UtcNow.AddHours(-5)
                    },
                    new JobPosting
                    {
                        Title = "Fullstack Web Developer (.NET + Tailwind)",
                        CompanyName = "IT STEP Academy",
                        CompanyLogoUrl = "https://ui-avatars.com/api/?name=IT&background=1D4ED8&color=fff&size=128&bold=true",
                        Location = "Odesa, Ukraine",
                        WorkType = "Remote",
                        Description = "Develop modern educational portals and real-time student dashboards.",
                        PostedAt = DateTime.UtcNow.AddDays(-1)
                    },
                    new JobPosting
                    {
                        Title = "Backend C# Software Engineer",
                        CompanyName = "monobank",
                        CompanyLogoUrl = "https://ui-avatars.com/api/?name=mono&background=18181B&color=fff&size=128&bold=true",
                        Location = "Ukraine",
                        WorkType = "Remote",
                        Description = "Design resilient financial APIs and real-time notification pipelines.",
                        PostedAt = DateTime.UtcNow.AddDays(-2)
                    }
                );

                await context.SaveChangesAsync();
            }
        }
    }
}
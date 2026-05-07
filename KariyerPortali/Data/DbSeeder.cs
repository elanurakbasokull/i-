using KariyerPortali.Models;
using Microsoft.AspNetCore.Identity;

namespace KariyerPortali.Data
{
    public static class DbSeeder
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider service)
        {
            var userManager = service.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = service.GetRequiredService<RoleManager<IdentityRole>>();
            var context = service.GetRequiredService<ApplicationDbContext>();

            // 1. Roles
            string[] roles = { "Admin", "Company", "User" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // 2. Patron (Admin) Account
            var adminEmail = "admin@kariyer.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "Patron",
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(adminUser, "1234");
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }

            // 3. Job Types
            if (!context.JobTypes.Any())
            {
                context.JobTypes.AddRange(
                    new JobType { Name = "Tam Zamanlı" },
                    new JobType { Name = "Yarı Zamanlı" },
                    new JobType { Name = "Uzaktan" },
                    new JobType { Name = "Sözleşmeli" },
                    new JobType { Name = "Staj" }
                );
                await context.SaveChangesAsync();
            }

            // 4. Sample Companies & Rich Data
            if (!context.Companies.Any())
            {
                var techCo = new Company { Name = "TechFlow Solutions", Description = "Yazılım ve Yapay Zeka.", Website = "https://techflow.com", UserId = adminUser.Id };
                var financeCo = new Company { Name = "Global Finans Bank", Description = "Uluslararası Bankacılık.", Website = "https://globalfinans.com", UserId = adminUser.Id };
                var retailCo = new Company { Name = "Mega Market A.Ş.", Description = "Perakende ve Satış.", Website = "https://megamarket.com", UserId = adminUser.Id };
                
                context.Companies.AddRange(techCo, financeCo, retailCo);
                await context.SaveChangesAsync();

                var fullTimeId = context.JobTypes.First(t => t.Name == "Tam Zamanlı").Id;
                var remoteId = context.JobTypes.First(t => t.Name == "Uzaktan").Id;

                // --- 10 TEKNOLOJİ İLANI ---
                for(int i=1; i<=10; i++) {
                    context.JobListings.Add(new JobListing {
                        Title = i % 2 == 0 ? $"Yazılım Geliştirici v{i}" : $"Sistem Analisti v{i}",
                        Description = "Teknoloji departmanımızda görev alacak, modern stack'lere hakim ekip arkadaşları.",
                        Location = i < 5 ? "İstanbul" : "Uzaktan",
                        SalaryRange = $"₺{40000 + (i*2000)} - ₺{60000 + (i*2000)}",
                        CompanyId = techCo.Id, JobTypeId = i % 2 == 0 ? fullTimeId : remoteId, IsApproved = true
                    });
                }

                // --- 10 FİNANS İLANI ---
                for(int i=1; i<=10; i++) {
                    context.JobListings.Add(new JobListing {
                        Title = i % 2 == 0 ? $"Finans Uzmanı v{i}" : $"Portföy Yöneticisi v{i}",
                        Description = "Finansal analiz ve raporlama süreçlerinde deneyimli profesyoneller.",
                        Location = "Ankara",
                        SalaryRange = $"₺{35000 + (i*1500)} - ₺{55000 + (i*1500)}",
                        CompanyId = financeCo.Id, JobTypeId = fullTimeId, IsApproved = true
                    });
                }

                // --- 10 MUHASEBE İLANI ---
                for(int i=1; i<=10; i++) {
                    context.JobListings.Add(new JobListing {
                        Title = i % 2 == 0 ? $"Genel Muhasebe Sorumlusu v{i}" : $"Maliyet Muhasebecisi v{i}",
                        Description = "Şirketimizin muhasebe kayıtlarını tutacak ve beyannameleri hazırlayacak.",
                        Location = "İstanbul",
                        SalaryRange = $"₺{30000 + (i*1000)} - ₺{45000 + (i*1000)}",
                        CompanyId = retailCo.Id, JobTypeId = fullTimeId, IsApproved = true
                    });
                }

                // --- 10 SATIŞ/PAZARLAMA İLANI ---
                for(int i=1; i<=10; i++) {
                    context.JobListings.Add(new JobListing {
                        Title = i % 2 == 0 ? $"Satış Temsilcisi v{i}" : $"Pazarlama Müdürü v{i}",
                        Description = "Saha satış veya dijital pazarlama konusunda tecrübeli.",
                        Location = "İzmir",
                        SalaryRange = $"₺{25000 + (i*1200)} - ₺{70000}",
                        CompanyId = retailCo.Id, JobTypeId = fullTimeId, IsApproved = true
                    });
                }

                await context.SaveChangesAsync();
            }
        }
    }
}

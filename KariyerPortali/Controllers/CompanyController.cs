using KariyerPortali.Data;
using KariyerPortali.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KariyerPortali.Controllers
{
    [Authorize(Roles = "Company")]
    public class CompanyController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CompanyController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> MyJobs()
        {
            var user = await _userManager.GetUserAsync(User);
            var company = await _context.Companies.FirstOrDefaultAsync(c => c.UserId == user.Id);
            
            if (company == null) return RedirectToAction("CreateProfile");

            var jobs = await _context.JobListings
                .Include(j => j.JobType)
                .Include(j => j.Applications)
                .Where(j => j.CompanyId == company.Id)
                .OrderByDescending(j => j.CreatedDate)
                .ToListAsync();

            return View(jobs);
        }

        // --- BAŞVURU YÖNETİMİ ---
        public async Task<IActionResult> Applications()
        {
            var user = await _userManager.GetUserAsync(User);
            var company = await _context.Companies.FirstOrDefaultAsync(c => c.UserId == user.Id);
            
            if (company == null) return RedirectToAction("CreateProfile");

            // Şirketin tüm ilanlarına gelen başvuruları getir
            var applications = await _context.JobApplications
                .Include(a => a.JobListing)
                .Include(a => a.User)
                .Where(a => a.JobListing!.CompanyId == company.Id)
                .OrderByDescending(a => a.AppliedDate)
                .ToListAsync();

            return View(applications);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateApplicationStatus(int id, string status)
        {
            var app = await _context.JobApplications.FindAsync(id);
            if (app == null) return NotFound();

            app.Status = status;
            await _context.SaveChangesAsync();
            
            TempData["Success"] = $"Başvuru durumu '{status}' olarak güncellendi.";
            return RedirectToAction(nameof(Applications));
        }

        [HttpPost]
        public async Task<IActionResult> DeleteApplication(int id)
        {
            var app = await _context.JobApplications.FindAsync(id);
            if (app == null) return NotFound();

            _context.JobApplications.Remove(app);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Başvuru başarıyla silindi.";
            return RedirectToAction(nameof(Applications));
        }

        // --- PROFİL VE İLAN İŞLEMLERİ ---
        public IActionResult CreateProfile() => View();

        [HttpPost]
        public async Task<IActionResult> CreateProfile(Company company)
        {
            var user = await _userManager.GetUserAsync(User);
            company.UserId = user!.Id;
            _context.Companies.Add(company);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(MyJobs));
        }

        public async Task<IActionResult> PostJob()
        {
            ViewBag.JobTypeId = await _context.JobTypes.ToListAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> PostJob(JobListing job)
        {
            var user = await _userManager.GetUserAsync(User);
            var company = await _context.Companies.FirstOrDefaultAsync(c => c.UserId == user!.Id);
            
            job.CompanyId = company!.Id;
            job.CreatedDate = DateTime.Now;
            job.IsApproved = false; // Admin onayı bekleyecek

            _context.JobListings.Add(job);
            await _context.SaveChangesAsync();
            
            TempData["Success"] = "İlanınız başarıyla gönderildi, admin onayından sonra yayına alınacaktır.";
            return RedirectToAction(nameof(MyJobs));
        }

        // --- İLAN DÜZENLEME VE SİLME ---
        public async Task<IActionResult> EditJob(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var company = await _context.Companies.FirstOrDefaultAsync(c => c.UserId == user!.Id);
            
            var job = await _context.JobListings.FirstOrDefaultAsync(j => j.Id == id && j.CompanyId == company!.Id);
            if (job == null) return NotFound();

            ViewBag.JobTypeId = await _context.JobTypes.ToListAsync();
            return View(job);
        }

        [HttpPost]
        public async Task<IActionResult> EditJob(JobListing job)
        {
            var user = await _userManager.GetUserAsync(User);
            var company = await _context.Companies.FirstOrDefaultAsync(c => c.UserId == user!.Id);

            if (job.CompanyId != company!.Id) return Unauthorized();

            job.IsApproved = false; // Editing requires re-approval
            _context.Update(job);
            await _context.SaveChangesAsync();
            
            TempData["Success"] = "İlan güncellendi ve tekrar onay sürecine alındı.";
            return RedirectToAction(nameof(MyJobs));
        }

        [HttpPost]
        public async Task<IActionResult> DeleteJob(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var company = await _context.Companies.FirstOrDefaultAsync(c => c.UserId == user!.Id);
            
            var job = await _context.JobListings.FirstOrDefaultAsync(j => j.Id == id && j.CompanyId == company!.Id);
            if (job == null) return NotFound();

            _context.JobListings.Remove(job);
            await _context.SaveChangesAsync();
            
            TempData["Success"] = "İlan başarıyla silindi.";
            return RedirectToAction(nameof(MyJobs));
        }
    }
}

using KariyerPortali.Data;
using KariyerPortali.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KariyerPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // --- İŞ İLANI YÖNETİMİ ---
        public async Task<IActionResult> Dashboard()
        {
            ViewBag.TotalJobs = await _context.JobListings.CountAsync();
            ViewBag.TotalApplications = await _context.JobApplications.CountAsync();
            ViewBag.TotalCompanies = await _context.Companies.CountAsync();

            // Onay bekleyen ilanlar
            var pendingJobs = await _context.JobListings
                .Include(j => j.Company)
                .Include(j => j.JobType)
                .Where(j => !j.IsApproved)
                .OrderByDescending(j => j.CreatedDate)
                .ToListAsync();

            return View(pendingJobs);
        }

        [HttpPost]
        public async Task<IActionResult> ApproveJob(int id)
        {
            var job = await _context.JobListings.FindAsync(id);
            if (job == null) return NotFound();

            job.IsApproved = true;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Dashboard));
        }

        [HttpPost]
        public async Task<IActionResult> DeleteJob(int id)
        {
            var job = await _context.JobListings.FindAsync(id);
            if (job == null) return NotFound();

            _context.JobListings.Remove(job);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Dashboard));
        }

        // --- BAŞVURU YÖNETİMİ (PATRON ÖZEL) ---
        public async Task<IActionResult> Applications()
        {
            var applications = await _context.JobApplications
                .Include(a => a.JobListing)
                .Include(a => a.User)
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

            TempData["Success"] = "Başvuru kaydı silindi.";
            return RedirectToAction(nameof(Applications));
        }
    }
}

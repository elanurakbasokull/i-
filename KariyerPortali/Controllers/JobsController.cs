using KariyerPortali.Data;
using KariyerPortali.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace KariyerPortali.Controllers
{
    public class JobsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public JobsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index(string? searchString, string? location, string? sortOrder)
        {
            var jobsQuery = _context.JobListings
                .Include(j => j.Company)
                .Include(j => j.JobType)
                .Where(j => j.IsApproved)
                .AsQueryable();

            // --- FILTERS ---
            if (!string.IsNullOrEmpty(searchString))
            {
                jobsQuery = jobsQuery.Where(j => j.Title.Contains(searchString) || 
                                               (j.Description != null && j.Description.Contains(searchString)));
            }

            if (!string.IsNullOrEmpty(location) && location != "Tüm Türkiye")
            {
                jobsQuery = jobsQuery.Where(j => j.Location != null && j.Location.Contains(location));
            }

            // --- SORTING ---
            ViewBag.CurrentSort = sortOrder;
            switch (sortOrder)
            {
                case "newest":
                    jobsQuery = jobsQuery.OrderByDescending(j => j.CreatedDate);
                    break;
                case "highest_salary":
                    // Maaş stringinden sayısal değeri ayıkla (Örn: "₺65.000" -> 65000)
                    var jobsList = await jobsQuery.ToListAsync();
                    var sortedList = jobsList.OrderByDescending(j => GetSalaryValue(j.SalaryRange)).ToList();
                    ViewBag.JobTypes = await _context.JobTypes.ToListAsync();
                    ViewBag.SearchString = searchString;
                    ViewBag.Location = location;
                    return View(sortedList);
                default:
                    jobsQuery = jobsQuery.OrderByDescending(j => j.CreatedDate);
                    break;
            }

            ViewBag.JobTypes = await _context.JobTypes.ToListAsync();
            ViewBag.SearchString = searchString;
            ViewBag.Location = location;
            
            return View(await jobsQuery.ToListAsync());
        }

        private int GetSalaryValue(string? salaryRange)
        {
            if (string.IsNullOrEmpty(salaryRange)) return 0;
            // İlk sayıyı bul (Örn: ₺50.000 - ₺70.000 içinden 50000'i alır)
            var match = Regex.Match(salaryRange, @"\d+[\d\.]*");
            if (match.Success)
            {
                var val = match.Value.Replace(".", "");
                return int.TryParse(val, out int result) ? result : 0;
            }
            return 0;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var job = await _context.JobListings
                .Include(j => j.Company)
                .Include(j => j.JobType)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (job == null) return NotFound();
            return View(job);
        }

        [HttpPost]
        public async Task<IActionResult> Apply(int jobId)
        {
            if (!User.Identity!.IsAuthenticated)
            {
                TempData["Error"] = "İlana başvurmak için giriş yapmanız gerekmektedir.";
                return RedirectToPage("/Account/Login", new { area = "Identity", returnUrl = Url.Action("Details", new { id = jobId }) });
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var alreadyApplied = await _context.JobApplications
                .AnyAsync(a => a.JobListingId == jobId && a.UserId == user.Id);

            if (alreadyApplied)
            {
                TempData["Error"] = "Bu ilana zaten başvurdunuz.";
                return RedirectToAction("Details", new { id = jobId });
            }

            _context.JobApplications.Add(new JobApplication
            {
                JobListingId = jobId,
                UserId = user.Id,
                AppliedDate = DateTime.Now,
                Status = "Beklemede"
            });
            await _context.SaveChangesAsync();

            TempData["Success"] = "🎉 Başvurunuz başarıyla alındı!";
            return RedirectToAction("Index");
        }
    }
}

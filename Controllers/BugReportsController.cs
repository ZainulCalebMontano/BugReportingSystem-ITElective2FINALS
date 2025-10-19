using BugReportingSystem_Montano.Models;
using BugReportingSystem_Montano.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BugReportingSystem_Montano.Controllers
{
    [Authorize]
    public class BugReportsController : Controller
    {
        private readonly IBugReportRepository _repo;
        private readonly UserManager<IdentityUser> _userManager;

        public BugReportsController(IBugReportRepository repo, UserManager<IdentityUser> userManager)
        {
            _repo = repo;
            _userManager = userManager;
        }

        // GET: /BugReports
        public async Task<IActionResult> Index()
        {
            if (User.IsInRole("Admin"))
            {
                var all = await _repo.GetAllAsync();
                return View(all);
            }
            var userId = _userManager.GetUserId(User);
            var my = await _repo.GetByUserAsync(userId);
            return View(my);
        }

        // GET: /BugReports/Create
        public IActionResult Create()
        {
            return View(new BugReport());
        }

        // POST: /BugReports/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BugReport model)
        {
            if (!ModelState.IsValid) return View(model);
            model.SubmittedById = _userManager.GetUserId(User);
            model.SubmittedAt = DateTime.UtcNow;
            model.Status = BugStatus.New;
            await _repo.CreateAsync(model);
            return RedirectToAction(nameof(Index));
        }

        // GET: /BugReports/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var r = await _repo.GetByIdAsync(id);
            if (r == null) return NotFound();
            if (!User.IsInRole("Admin") && r.SubmittedById != _userManager.GetUserId(User)) return Forbid();
            return View(r);
        }

        // GET: /BugReports/Edit/5 (Admin only to change status/comment)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var r = await _repo.GetByIdAsync(id);
            if (r == null) return NotFound();
            return View(r);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, BugReport model)
        {
            if (id != model.Id) return BadRequest();
            var r = await _repo.GetByIdAsync(id);
            if (r == null) return NotFound();

            r.Status = model.Status;
            r.AdminComment = model.AdminComment;
            await _repo.UpdateAsync(r);
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var r = await _repo.GetByIdAsync(id);
            if (r == null) return NotFound();
            return View(r);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _repo.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
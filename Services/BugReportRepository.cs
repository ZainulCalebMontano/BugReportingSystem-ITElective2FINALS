using BugReportingSystem_Montano.Data;
using BugReportingSystem_Montano.Models;
using BugReportingSystem_Montano.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BugReportingSystem_Montano.Services
{
    public class BugReportRepository : IBugReportRepository
    {
        private readonly ApplicationDbContext _db;

        public BugReportRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<BugReport> CreateAsync(BugReport report)
        {
            _db.BugReports.Add(report);
            await _db.SaveChangesAsync();
            return report;
        }

        public async Task DeleteAsync(int id)
        {
            var r = await _db.BugReports.FindAsync(id);
            if (r != null)
            {
                _db.BugReports.Remove(r);
                await _db.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<BugReport>> GetAllAsync()
        {
            return await _db.BugReports.OrderByDescending(x => x.SubmittedAt).ToListAsync();
        }

        public async Task<BugReport?> GetByIdAsync(int id)
        {
            return await _db.BugReports.FindAsync(id);
        }

        public async Task<IEnumerable<BugReport>> GetByUserAsync(string userId)
        {
            return await _db.BugReports.Where(x => x.SubmittedById == userId).OrderByDescending(x => x.SubmittedAt).ToListAsync();
        }

        public async Task UpdateAsync(BugReport report)
        {
            _db.BugReports.Update(report);
            await _db.SaveChangesAsync();
        }
    }
}
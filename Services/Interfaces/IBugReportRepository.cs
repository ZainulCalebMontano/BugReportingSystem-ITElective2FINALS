using BugReportingSystem_Montano.Models;

namespace BugReportingSystem_Montano.Services.Interfaces
{
    public interface IBugReportRepository
    {
        Task<IEnumerable<BugReport>> GetAllAsync();
        Task<BugReport?> GetByIdAsync(int id);
        Task<BugReport> CreateAsync(BugReport report);
        Task UpdateAsync(BugReport report);
        Task DeleteAsync(int id);
        Task<IEnumerable<BugReport>> GetByUserAsync(string userId);
    }
}
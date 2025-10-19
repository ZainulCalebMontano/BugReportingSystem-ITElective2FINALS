using System.ComponentModel.DataAnnotations;

namespace BugReportingSystem_Montano.Models
{
    public enum BugStatus
    {
        New,
        InProgress,
        Resolved,
        Closed
    }

    public class BugReport
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }

        public string SubmittedById { get; set; }

        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

        public BugStatus Status { get; set; } = BugStatus.New;

        public string? AdminComment { get; set; }
    }
}
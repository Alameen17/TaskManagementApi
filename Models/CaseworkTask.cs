using System.ComponentModel.DataAnnotations;

namespace TaskManagementApi.Models
{
    public enum TaskStatus
    {
        Pending,
        InProgress,
        Completed,
        OnHold
    }

    public class CaseworkTask
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200, MinimumLength = 1)]
        public string Title { get; set; } = string.Empty;

        [StringLength(2000)]
        public string? Description { get; set; }

        [Required]
        public TaskStatus Status { get; set; } = TaskStatus.Pending;

        [Required]
        public DateTime DueDateTime { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
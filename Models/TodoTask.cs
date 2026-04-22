namespace Task_Manager.Models
{
    public class TodoTask
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime? DueDate { get; set; }

        public TodoPriority Priority { get; set; } = TodoPriority.Medium;

        public TodoStatus Status { get; set; } = TodoStatus.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }
    }
}
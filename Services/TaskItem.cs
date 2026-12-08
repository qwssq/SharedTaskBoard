using System;

namespace WebApplication1.Services
{
    public class TaskItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsDeleted { get; set; }

        public TaskItem Clone()
        {
            return new TaskItem
            {
                Id = Id,
                Title = Title,
                IsCompleted = IsCompleted,
                CreatedAt = CreatedAt,
                IsDeleted = IsDeleted
            };
        }
    }
}

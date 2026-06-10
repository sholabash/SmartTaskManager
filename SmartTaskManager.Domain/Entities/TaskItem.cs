using SmartTaskManager.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartTaskManager.Domain.Entities
{
    public class TaskItem
    {
        public int Id { get; private set; }
        public string Title { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public PriorityLevel Priority { get; private set; } = PriorityLevel.Medium;
        public string AiSuggestedPriority { get; private set; } = string.Empty;
        public string AiSuggestions { get; private set; } = string.Empty;
        public bool IsCompleted { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? DueDate { get; private set; }

        private TaskItem() { } // EF Core requires this

        public static TaskItem Create(string title, string description, DateTime? dueDate = null)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title is required", nameof(title));

            return new TaskItem
            {
                Title = title.Trim(),
                Description = description?.Trim() ?? string.Empty,
                DueDate = dueDate,
                CreatedAt = DateTime.UtcNow
            };
        }

        public void MarkComplete() => IsCompleted = true;
        public void MarkIncomplete() => IsCompleted = false;

        public void SetAiAnalysis(string suggestedPriority, string suggestions)
        {
            AiSuggestedPriority = suggestedPriority;
            AiSuggestions = suggestions;
        }

        public void Update(string title, string description, DateTime? dueDate)
        {
            Title = title.Trim();
            Description = description?.Trim() ?? string.Empty;
            DueDate = dueDate;
        }
    }
}

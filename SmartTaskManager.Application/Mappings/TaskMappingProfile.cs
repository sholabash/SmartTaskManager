using SmartTaskManager.Application.DTOs;
using SmartTaskManager.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartTaskManager.Application.Mappings
{

    public static class TaskMappingProfile
    {
        public static TaskResponse ToResponse(this TaskItem task) => new()
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Priority = task.Priority.ToString(),
            AiSuggestedPriority = task.AiSuggestedPriority,
            AiSuggestions = task.AiSuggestions,
            IsCompleted = task.IsCompleted,
            CreatedAt = task.CreatedAt,
            DueDate = task.DueDate
        };

        public static IReadOnlyList<TaskResponse> ToResponseList(this IEnumerable<TaskItem> tasks) =>
            tasks.Select(t => t.ToResponse()).ToList();
    }
}

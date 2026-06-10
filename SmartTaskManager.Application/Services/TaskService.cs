using SmartTaskManager.Application.DTOs;
using SmartTaskManager.Application.Mappings;
using SmartTaskManager.Domain.Entities;
using SmartTaskManager.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartTaskManager.Application.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _repository;
        private readonly IAiService _aiService;

        public TaskService(ITaskRepository repository, IAiService aiService)
        {
            _repository = repository;
            _aiService = aiService;
        }

        public async Task<TaskResponse> CreateTaskAsync(CreateTaskRequest request)
        {
            var task = TaskItem.Create(request.Title, request.Description, request.DueDate);

            var aiResult = await _aiService.AnalyzeTaskAsync(task.Title, task.Description);
            task.SetAiAnalysis(aiResult.SuggestedPriority, aiResult.Suggestions);

            await _repository.AddAsync(task);
            return task.ToResponse();
        }

        public async Task<TaskResponse?> GetTaskByIdAsync(int id)
        {
            var task = await _repository.GetByIdAsync(id);
            return task?.ToResponse();
        }

        public async Task<IReadOnlyList<TaskResponse>> GetAllTasksAsync()
        {
            var tasks = await _repository.GetAllAsync();
            return tasks.ToResponseList();
        }

        public async Task<IReadOnlyList<TaskResponse>> GetPendingTasksAsync()
        {
            var tasks = await _repository.GetPendingAsync();
            return tasks.ToResponseList();
        }

        public async Task<TaskResponse> UpdateTaskAsync(int id, UpdateTaskRequest request)
        {
            var task = await _repository.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Task {id} not found");

            task.Update(request.Title, request.Description, request.DueDate);
            await _repository.UpdateAsync(task);
            return task.ToResponse();
        }

        public async Task<bool> DeleteTaskAsync(int id)
        {
            if (!await _repository.ExistsAsync(id))
                return false;

            await _repository.DeleteAsync(id);
            return true;
        }

        public async Task<TaskResponse> ToggleCompleteAsync(int id)
        {
            var task = await _repository.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Task {id} not found");

            if (task.IsCompleted)
                task.MarkIncomplete();
            else
                task.MarkComplete();

            await _repository.UpdateAsync(task);
            return task.ToResponse();
        }

        public async Task<TaskInsightsDto> GetInsightsAsync()
        {
            var allTasks = await _repository.GetAllAsync();
            var tasks = allTasks.ToList();

            var completed = tasks.Count(t => t.IsCompleted);
            var pending = tasks.Count - completed;
            var highPriorityPending = tasks.Count(t => !t.IsCompleted &&
                (t.AiSuggestedPriority == "High" || t.AiSuggestedPriority == "Critical"));

            return new TaskInsightsDto
            {
                TotalTasks = tasks.Count,
                Completed = completed,
                Pending = pending,
                HighPriorityPending = highPriorityPending,
                CompletionRate = tasks.Count > 0 ? (completed * 100.0 / tasks.Count) : 0,
                PriorityDistribution = tasks.GroupBy(t => t.AiSuggestedPriority)
                    .ToDictionary(g => g.Key, g => g.Count())
            };
        }
    }
}

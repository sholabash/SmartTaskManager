using SmartTaskManager.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartTaskManager.Application.Services
{
    public interface ITaskService
    {
        Task<TaskResponse> CreateTaskAsync(CreateTaskRequest request);
        Task<TaskResponse?> GetTaskByIdAsync(int id);
        Task<IReadOnlyList<TaskResponse>> GetAllTasksAsync();
        Task<IReadOnlyList<TaskResponse>> GetPendingTasksAsync();
        Task<TaskResponse> UpdateTaskAsync(int id, UpdateTaskRequest request);
        Task<bool> DeleteTaskAsync(int id);
        Task<TaskResponse> ToggleCompleteAsync(int id);
        Task<TaskInsightsDto> GetInsightsAsync();
    }

}

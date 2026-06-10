using SmartTaskManager.Domain.Entities;
using SmartTaskManager.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartTaskManager.Domain.Interfaces
{
    public interface ITaskRepository
    {
        Task<TaskItem?> GetByIdAsync(int id);
        Task<IReadOnlyList<TaskItem>> GetAllAsync();
        Task<IReadOnlyList<TaskItem>> GetPendingAsync();
        Task<IReadOnlyList<TaskItem>> GetByPriorityAsync(PriorityLevel priority);
        Task AddAsync(TaskItem task);
        Task UpdateAsync(TaskItem task);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}

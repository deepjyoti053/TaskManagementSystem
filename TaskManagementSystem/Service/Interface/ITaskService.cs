using TaskManagementSystem.DTOs;
using TaskManagementSystem.Models;

namespace TaskManagementSystem.Service.Interface
{
    public interface ITaskService
    {
         Task<List<TaskDto>> GetAllTasksAsync();
         Task<List<TaskDto>> GetTasksForUserAsync(string userId);
         Task<List<TaskDto>> GetTasksByManagerAsync(string managerId);
         Task CreateTaskAsync(CreateTaskDto dto, string managerId);

         Task<TaskItem?> GetTaskByIdAsync(int id);
         Task UpdateTaskAsync(int id, TaskItem task);
         Task UpdateTaskStatusAsync(int id, string status);

    }
}

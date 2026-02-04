using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Data;
using TaskManagementSystem.DTOs;
using TaskManagementSystem.Models;
using TaskManagementSystem.Service.Interface;

namespace TaskManagementSystem.Service.Implementation
{
    public class TaskService : ITaskService
    {
        private readonly ApplicationDbContext _context;

        public TaskService(ApplicationDbContext context)
        {
            _context = context;
        }

       

        public async Task<List<TaskDto>> GetAllTasksAsync()
        {
            return await _context.TaskItems.Select(t => new TaskDto
            {
                Id = t.Id,
                Title = t.Title,
                Status = t.status,
                Priority = t.priority,
                Deadline = t.Deadline
            }).ToListAsync();
        }

        public async Task<List<TaskDto>> GetTasksForUserAsync(string userId)
        {
            return await _context.TaskItems.Where(t => t.AssignedUserId == userId).Select(t => new TaskDto
            {
                Id = t.Id,
                Title = t.Title,
                Status = t.status,
                Priority = t.priority,
                Deadline = t.Deadline
            }).ToListAsync();
        }

        public async Task<List<TaskDto>> GetTasksByManagerAsync(string managerId)
        {
            return await _context.TaskItems.Where(t => t.ManagerId == managerId).Select(t => new TaskDto
            {
                Id = t.Id,
                Title = t.Title,
                Status = t.status,
                Priority = t.priority,
                Deadline = t.Deadline
            }).ToListAsync();
        }


        public async Task CreateTaskAsync(CreateTaskDto dto, string managerId)
        {
            var task = new TaskItem
            {
                Title = dto.Title,
                Description = dto.Description,
                priority = dto.Priority,
                Deadline = dto.Deadline,
                AssignedUserId = dto.AssignedUserId,
                ManagerId = managerId,
                status = "To Do",
                CreatedAt = DateTime.Now
            };
            
            await _context.TaskItems.AddAsync(task);
            await _context.SaveChangesAsync();
        }

        public async Task<TaskItem?> GetTaskByIdAsync(int id)
        {

           return await _context.TaskItems.FindAsync(id);
        
        
        }

        public async Task UpdateTaskAsync(int id, TaskItem task)
        {
            _context.TaskItems.Update(task);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateTaskStatusAsync(int id, string status)
        {
            var task = await _context.TaskItems.FindAsync(id);
            if (task != null)
            {
                task.status = status;
                await _context.SaveChangesAsync();
            }
        }



    }
}

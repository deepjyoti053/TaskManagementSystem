using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Data;
using TaskManagementSystem.DTOs;
using TaskManagementSystem.Models;
using TaskManagementSystem.Service.Implementation;
using TaskManagementSystem.Service.Interface;

namespace TaskManagementSystem.Controllers
{
    [Authorize]
    public class TasksController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ITaskService _taskService;


        public TasksController(UserManager<ApplicationUser> userManager, ITaskService taskService) 
        {
            _userManager = userManager;
            _taskService = taskService;

        }


        [Authorize(Roles = "Admin, Manager, User")]
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            List<TaskDto> tasks;

            if (User.IsInRole("Admin"))
            {
                tasks = await _taskService.GetAllTasksAsync();
            }
            else if (User.IsInRole("Manager"))
            {
                tasks = await _taskService.GetTasksByManagerAsync(userId);
            }
            else
            {
                tasks = await _taskService.GetTasksForUserAsync(userId);
            }

            return View(tasks);
        }

        [Authorize(Roles = "Admin, Manager")]
        public async Task<IActionResult> Create()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            List<ApplicationUser> usersToAssign;

            if (User.IsInRole("Admin"))
            {
                usersToAssign = await _userManager.Users.Where(u => u.Id != user.Id).ToListAsync();
            }
            else // Manager
            {
                usersToAssign = await _userManager.Users
                    .Where(u => u.TeamId == user.TeamId && u.Id != user.Id && u.TeamId != null)
                    .ToListAsync();
            }
            
            ViewBag.Users = usersToAssign;
            return View();
        }


        [HttpPost]
        [Authorize(Roles = "Admin, Manager")]
        public async Task<IActionResult> Create(CreateTaskDto dto)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            if (!ModelState.IsValid)
            {
                List<ApplicationUser> usersToAssign;
                if (User.IsInRole("Admin"))
                {
                    usersToAssign = await _userManager.Users.Where(u => u.Id != user.Id).ToListAsync();
                }
                else
                {
                    usersToAssign = await _userManager.Users
                        .Where(u => u.TeamId == user.TeamId && u.Id != user.Id && u.TeamId != null)
                        .ToListAsync();
                }
                ViewBag.Users = usersToAssign;
                return View(dto);
            }

            var managerId = user.Id;
            await _taskService.CreateTaskAsync(dto, managerId);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            await _taskService.UpdateTaskStatusAsync(id, status);
            return RedirectToAction(nameof(Index));
        }




    }
}

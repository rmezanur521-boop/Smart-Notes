using Microsoft.AspNetCore.Mvc;
using SmartNotes.Core.Entities;
using SmartNotes.Core.Interfaces;
using SmartNotes.Web.Models.ViewModels;

namespace SmartNotes.Web.Controllers
{
    public class TasksController : Controller
    {
        private readonly ITaskService _taskService;

        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        // GET: /Tasks
        public async Task<IActionResult> Index()
        {
            var tasks = await _taskService.GetAllAsync();
            return View(tasks);
        }

        // ?? AJAX: Get all tasks as JSON ??????????????????????????
        [HttpGet]
        public async Task<IActionResult> GetTasks()
        {
            var tasks = await _taskService.GetAllAsync();
            return Json(tasks);
        }

        // ?? AJAX: Create task ????????????????????????????????????
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromBody] TaskViewModel vm)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var task = new TaskItem
            {
                Title = vm.Title,
                Description = vm.Description,
                Priority = vm.Priority,
                DueDate = vm.DueDate
            };

            var created = await _taskService.CreateAsync(task);
            return Json(new { success = true, task = created });
        }

        // ?? AJAX: Update task ????????????????????????????????????
        [HttpPut]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int id, [FromBody] TaskViewModel vm)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var task = new TaskItem
            {
                Title = vm.Title,
                Description = vm.Description,
                Priority = vm.Priority,
                DueDate = vm.DueDate
            };

            var updated = await _taskService.UpdateAsync(id, task);
            if (updated == null) return NotFound();

            return Json(new { success = true, task = updated });
        }

        // ?? AJAX: Toggle complete ????????????????????????????????
        [HttpPost]
        public async Task<IActionResult> ToggleComplete(int id)
        {
            var result = await _taskService.ToggleCompleteAsync(id);
            if (!result) return NotFound();
            return Json(new { success = true });
        }

        // ?? AJAX: Update priority ????????????????????????????????
        [HttpPost]
        public async Task<IActionResult> UpdatePriority(int id, [FromBody] int priority)
        {
            var result = await _taskService.UpdatePriorityAsync(id, (Core.Enums.Priority)priority);
            if (!result) return NotFound();
            return Json(new { success = true });
        }

        // ?? AJAX: Delete task ????????????????????????????????????
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _taskService.DeleteAsync(id);
            if (!result) return NotFound();
            return Json(new { success = true });
        }
    }
}
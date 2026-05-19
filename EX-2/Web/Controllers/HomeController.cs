using Microsoft.AspNetCore.Mvc;
using NTierTodoApp.Business;

namespace NTierTodoApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly TaskService _taskService;

        public HomeController(TaskService service)
        {
            _taskService = service;
        }

        public IActionResult Index()
        {
            var tasks = _taskService.GetTasks();
            return View(tasks);
        }

        [HttpPost]
        public IActionResult AddTask(string title)
        {
            if (!string.IsNullOrWhiteSpace(title))
                _taskService.AddTask(title);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult CompleteTask(int id)
        {
            _taskService.CompleteTask(id);
            return RedirectToAction("Index");
        }

        // TODO: تنفيذ إجراء لحذف المهمة
        [HttpPost]
        public IActionResult DeleteTask(int id)
        {
            _taskService.DeleteTask(id);
            return RedirectToAction("Index");
        }
    }
}
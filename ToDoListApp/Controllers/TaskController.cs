using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToDoListApp.Data;
using ToDoListApp.Models;

namespace ToDoListApp.Controllers
{
    [Authorize]
    public class TaskController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public TaskController(ApplicationDbContext context
            , UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        //GET: Tasks

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var tasks = await _context.TaskItems
                .Where(x => x.UserId == userId)
                .ToListAsync();
            return View(tasks);
        }

        public IActionResult Create()
        {
            return View();
        }

        //POST : Tasks/Create
        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Create([Bind("Title,IsCompleted")] TaskItem taskItem)
        {
            if (ModelState.IsValid)
            {
                taskItem.UserId = _userManager.GetUserId(User);
                _context.Add(taskItem);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(taskItem);
        }

        //GET: Tasks/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {

            if(id == null) return NotFound();   
            var taskItem = await _context.TaskItems.FindAsync(id);
            if (taskItem == null || taskItem.UserId != _userManager.GetUserId(User)) return NotFound();
            return View (taskItem);
        }


        //POST : Tasks/Edit/5
           [HttpPost]
        [ValidateAntiForgeryToken]   
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,IsCompleted,UserId")] TaskItem taskItem)
        {
            if (id != taskItem.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(taskItem);
                    await _context.SaveChangesAsync();
                }
                catch(DbUpdateConcurrencyException)
                {
                    if(!_context.TaskItems.Any(e=> e.Id == taskItem.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(taskItem);
        }

        //GET: Tasks/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if(id==null) return NotFound();
            var taskItem = await _context.TaskItems
                .FirstOrDefaultAsync(m=> m.Id == id && m.UserId == _userManager.GetUserId(User));
            if(taskItem == null) return NotFound(); 
            return View(taskItem);
        }

        //POST : Tasks/Delete/5

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var taskItem = await _context.TaskItems.FindAsync(id);
            if(taskItem != null && taskItem.UserId == _userManager.GetUserId(User))
            {
                _context.TaskItems.Remove(taskItem);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }






    }
}

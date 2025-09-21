using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DbApproach.Models;
using System.Diagnostics;

namespace DbApproach.Controllers
{
    public class HomeController : Controller
    {
        private readonly StudentDBContext _db;

        public HomeController(StudentDBContext db)
        {
            _db = db;
        }

        // GET: Home/Index
        public async Task<IActionResult> Index()
        {
            // var students = await _db.Students.ToListAsync();
            // return View(students);

            //another way of writing the above code

            return _db.Students != null ?
            View(await _db.Students.ToListAsync()) :
            Problem("Entity set 'StudentDBContext.Students'  is null.");
        }

        // GET: Home/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null|| _db.Students==null) return NotFound();

            var student = await _db.Students.FirstOrDefaultAsync(s => s.Id == id);
            if (student == null) return NotFound();

            return View(student);
        }

        // GET: Home/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Home/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Student student)
        {
            if (!ModelState.IsValid) return View(student);

            await _db.Students.AddAsync(student);
            await _db.SaveChangesAsync();
            TempData["Insert_Success"] = "Student record inserted successfully";
            return RedirectToAction(nameof(Index));
        }

        // GET: Home/Edit/5
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null|| _db.Students==null) return NotFound();

            var student = await _db.Students.FindAsync(id);
            if (student == null) return NotFound();

            return View(student);
        }

        // POST: Home/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, Student student)
        {
            if (id != student.Id) return NotFound();
            if (!ModelState.IsValid) return View(student);

            try
            {
                _db.Update(student);
                await _db.SaveChangesAsync();
                TempData["update_Success"] = "Student record updated successfully";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!StudentExists(student.Id)) return NotFound();
                else
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Home/Delete/5
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null) return NotFound();

            var student = await _db.Students.FirstOrDefaultAsync(s => s.Id == id);
            if (student == null) return NotFound();

            return View(student);
        }

        // POST: Home/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var student = await _db.Students.FindAsync(id);
            if (student != null)
            {
                _db.Students.Remove(student);
                await _db.SaveChangesAsync();
                TempData["delete_Success"] = "Student record deleted successfully";
            }

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() =>
            View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });

        private bool StudentExists(long id) => _db.Students.Any(e => e.Id == id);
    }
}
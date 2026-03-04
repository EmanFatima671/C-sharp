using System.Diagnostics;
using form.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Application_web.Models;
using System.Threading.Tasks;

namespace form.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly StudentDbContext studentDb;

        public HomeController(ILogger<HomeController> logger,StudentDbContext StudentDb)
           
        {
            _logger = logger;
           this.studentDb = StudentDb;
        }

        public async Task <IActionResult> Index()
        {

            var std = await studentDb.students.ToListAsync();
            return View(std );
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Student std)

        {
            if (ModelState.IsValid ) {

                studentDb.students.Add(std);
                studentDb.SaveChanges();
                return RedirectToAction("Index");

            }
            return View();
        }

        public async Task <IActionResult> Details(int id )
        {
            if (ModelState.IsValid)
            {
                var data = await studentDb.students.FirstOrDefaultAsync(x => x.Id == id);

                return View(data);
              
            }
            return NotFound();

        }
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || studentDb.students == null)
            {
                return NotFound();
            }
            var stdData = await studentDb.students.FindAsync(id);
                if (stdData == null)
            {
                return NotFound();
            }


            return View(stdData);
        }
        [HttpPost]

        public async Task<IActionResult> Edit(int? id, Student std)
        {
            if (id != std.Id) { 

            return NotFound();
        }
            if (ModelState.IsValid)
                {
                studentDb.students.Update(std);
                await studentDb.SaveChangesAsync();

                return RedirectToAction("index");
                
            }
            return View(std);
       
            }


        // GET: Students/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || studentDb.students == null)
            {
                return NotFound();
            }

            var stdData = await studentDb.students
                .FirstOrDefaultAsync(x => x.Id == id);

            if (stdData == null)
            {
                return NotFound();
            }

            return View(stdData); // Show confirmation page
        }

        // POST: Students/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (studentDb.students == null)
            {
                return Problem("Entity set 'studentDb.students' is null.");
            }

            var stdData = await studentDb.students.FindAsync(id);
            if (stdData != null)
            {
                studentDb.students.Remove(stdData);
                await studentDb.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index)); // Go back to list after deletion
        }


        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

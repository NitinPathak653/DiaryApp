using DiaryApp.Data;
using DiaryApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace DiaryApp.Controllers
{
    public class DiaryEntriesController : Controller
    {
        private readonly ApplicationDbContext _dbContext;

        public DiaryEntriesController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IActionResult Index()
        {
            List<DiaryEntry> objDiaryEntryList = _dbContext.DiaryEntries.ToList();
            return View(objDiaryEntryList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(DiaryEntry entry)
        {
            if (entry == null || entry.Title.Length < 3)
            {
                ModelState.AddModelError("Title", "Title length is too short, it should have minimum length of 3.");
            }
            else if (ModelState.IsValid)
            {
                _dbContext.DiaryEntries.Add(entry);
                _dbContext.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(entry);
        }

        public IActionResult Edit(int? id)
        {
            if(id == null || id == 0)
            {
                return NotFound();
            }

            DiaryEntry? entry = _dbContext.DiaryEntries.Find(id);

            if(entry == null)
            {
                return NotFound();
            }

            return View(entry);
        }

        [HttpPost]
        public IActionResult Edit(DiaryEntry entry)
        {
            if (entry == null || entry.Title.Length < 3)
            {
                ModelState.AddModelError("Title", "Title length is too short, it should have minimum length of 3.");
            }
            else if (ModelState.IsValid)
            {
                _dbContext.DiaryEntries.Update(entry);
                _dbContext.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(entry);
        }

        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }

            DiaryEntry? entry = _dbContext.DiaryEntries.Find(id);

            if (entry == null)
            {
                return NotFound();
            }

            return View(entry);
        }

        [HttpPost]
        public IActionResult Delete(DiaryEntry entry)
        {
             _dbContext.DiaryEntries.Remove(entry);
              _dbContext.SaveChanges();
              return RedirectToAction("Index");
        }
    }
}

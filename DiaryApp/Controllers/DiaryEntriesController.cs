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
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebExer.Models;

namespace WebExer.Controllers
{
    public class ProfessorsController : Controller
    {
        private readonly CollegeManage _context;

        public ProfessorsController(CollegeManage context)
        {  _context = context; }
        public IActionResult Index()
        {
            List<Professor> p = _context.professors_tab.Include(e => e.stream).ToList();
            return View(p);
        }

        public IActionResult Create()
        {
            ViewBag.StreamId = new SelectList(_context.streams_tab, "Id", "Name");
            return View();
        }
        [HttpPost]
        public IActionResult Create(Professor p) {
            _context.professors_tab.Add(p);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            Professor p = _context.professors_tab.Find(id);
            ViewBag.StreamId = new SelectList(_context.streams_tab, "Id", "Name",p.Id);
            return View(_context.professors_tab.Find(id));
        }
        [HttpPost]
        public IActionResult Edit(Professor p) {
            _context.professors_tab.Update(p);
            _context.SaveChanges();
            return RedirectToAction("Index");
        
        }

        public IActionResult Delete(int id)
        {

            return View(_context.professors_tab.Find(id));
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePost(Professor p)
        {

            _context.professors_tab.Remove(p);
            _context.SaveChanges();
            return RedirectToAction("Index");

        }
    }
}

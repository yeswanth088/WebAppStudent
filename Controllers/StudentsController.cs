using Microsoft.AspNetCore.Mvc;
using WebExer.Models;

using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace WebExer.Controllers
{
    public class StudentsController : Controller
    {
        private readonly CollegeManage _context;
        public StudentsController(CollegeManage context) {

            _context = context;
        
        }
        public IActionResult Index()
        {
            List<Student> s = _context.students_tab.Include(e => e.stream).Include(e=>e.parent).ToList();
            return View(s);

        }
        public IActionResult Create()
        {
            ViewBag.StreamId = new SelectList(_context.streams_tab, "Id", "Name");
            ViewBag.ParentId = new SelectList(_context.parents_tab, "Id", "Name");
            return View();
        }
        [HttpPost]
        public IActionResult Create(Student s)
        {
            _context.students_tab.Add(s);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult Edit(int id) {
            Student s= _context.students_tab.Find(id);
           
            ViewBag.StreamId = new SelectList(_context.streams_tab, "Id", "Name",s.Id);
            ViewBag.ParentId = new SelectList(_context.parents_tab, "Id", "Name",s.Id);
           return View(_context.students_tab.Find(id));
        
        }

        [HttpPost]
        public IActionResult Edit(Student s) {
            _context.students_tab.Update(s);
            _context.SaveChanges();
           return RedirectToAction("Index");
        
        }
        public IActionResult Delete(int id) {

            return View(_context.students_tab.Find(id));
        }
        [HttpPost,ActionName("Delete")]
        public IActionResult DeletePost(Student s)
        {

            _context.students_tab.Remove(s);
            _context.SaveChanges();
            return RedirectToAction("Index");

        }
    }
}

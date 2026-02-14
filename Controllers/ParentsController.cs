using Microsoft.AspNetCore.Mvc;
using WebExer.Models;

namespace WebExer.Controllers
{
    
    public class ParentsController : Controller
    {
        private readonly CollegeManage _context;
        public ParentsController(CollegeManage context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
           
            return View(_context.parents_tab.ToList());
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Parent p)
        {
            _context.parents_tab.Add(p);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult Edit(int id)
        {

            return View(_context.parents_tab.Find(id));
        }
        [HttpPost]
        public IActionResult Edit(Parent p)
        {
            _context.parents_tab.Update(p);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            return View(_context.parents_tab.Find(id));
        }
        [HttpPost, ActionName("Delete")]

        public IActionResult DeletePost(Parent p)
        {
            _context.parents_tab.Remove(p);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }


    }
}

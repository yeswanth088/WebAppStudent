using Microsoft.AspNetCore.Mvc;
using WebExer.Models;

namespace WebExer.Controllers
{
    public class StreamsController : Controller
    {
        private readonly CollegeManage _context;

        public StreamsController(CollegeManage context) 
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View(_context.streams_tab.ToList());
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Models.Stream s)
        {
            _context.streams_tab.Add(s);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult Edit(int id)
        {

            return View(_context.streams_tab.Find(id));
        }
        [HttpPost]
        public IActionResult Edit(Models.Stream s)
        {
            _context.streams_tab.Update(s);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            return View(_context.streams_tab.Find(id));
        }
        [HttpPost, ActionName("Delete")]

        public IActionResult DeletePost(Models.Stream s)
        {
            _context.streams_tab.Remove(s);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }



    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebExer.Models;

namespace WebExer.Controllers
{
    public class AdminsController : Controller
    {
        private readonly CollegeManage _context;

        public AdminsController(CollegeManage context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
               
            return View(_context.admins_tab.ToList());
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Admin a)
        {
            _context.admins_tab.Add(a);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult Edit(int id)
        {
            
            return View(_context.admins_tab.Find(id));
        }
        [HttpPost]
        public IActionResult Edit(Admin a)
        {
            _context.admins_tab.Update(a);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id) {
            return View(_context.admins_tab.Find(id));
        }
        [HttpPost,ActionName("Delete")]

        public IActionResult DeletePost(Admin a)
        {
            _context.admins_tab.Remove(a);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }



    }
}

using Library.Models;
using Library.Repo.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Library.Controllers
{
    public class BookController : Controller
    {
        readonly IBookRepo repo;
        public BookController(IBookRepo repo)
        {
            this.repo = repo;
        }


        public IActionResult Index()
        {
            var v = repo.GetAll();
            return View(v);
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();

        }

        [HttpPost]
        public IActionResult Add(Book book)
        {
        if(ModelState.IsValid)
            {
                repo.Add(book);
                repo.Save();
                return RedirectToAction("Index");
            }
        return View();
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var e = repo.GetById(id);
            return View(e);
        }
        [HttpPost]
        public IActionResult Edit(Book book)
        {
            repo.Update(book);
            repo.Save();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id) 
        { 
            repo.Delete(id);
            repo.Save();
            return RedirectToAction("Index");
           
        }






    }
}

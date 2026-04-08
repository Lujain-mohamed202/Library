using Library.Models;
using Library.Repo.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Library.Controllers
{
    public class MemberController : Controller
    {
        readonly IMemberRepo repo;
        public MemberController(IMemberRepo repo)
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
        public IActionResult Add(Member member)
        {
            if (ModelState.IsValid)
            {
                repo.Add(member);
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
        public IActionResult Edit(Member member)
        {
            repo.Update(member);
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

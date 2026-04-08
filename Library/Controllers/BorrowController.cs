using Library.Models;
using Library.Repo.Interfaces;
using Library.View_Models;
using Microsoft.AspNetCore.Mvc;

namespace Library.Controllers
{
    public class BorrowController : Controller
    {
        readonly IBorrowRepo repo;
        readonly IBookRepo bookrepo;
        readonly IMemberRepo memberrepo;
        public BorrowController(IBorrowRepo repo,IBookRepo bookRepo,IMemberRepo memberRepo)
        {
            this.repo=repo;
            this.bookrepo = bookRepo;
            this.memberrepo = memberRepo;
        }
        public IActionResult Index(string? status)
        {
            var g = repo.GetAll(status);
            return View(g);
        }
        [HttpGet]
        public IActionResult Add()
        {
            var vm = new BorrowVM
            {
                books = bookrepo.GetAll(),
                members = memberrepo.GetAll(),
            };
            return View(vm);
        }
        [HttpPost]
        public IActionResult Add(BorrowVM vm) {
            var b = new Borrow
            {
                BorrowId = vm.BorrowId,
                ReturnDate = vm.ReturnDate,
                BorrowDate = vm.BorrowDate,
                Status = vm.Status,
                MemberId=vm.MemberId,
                BookId=vm.BookId,


            };
            repo.Add(b);
            repo.Save();
            return RedirectToAction("Index");
        }


       

    }
}

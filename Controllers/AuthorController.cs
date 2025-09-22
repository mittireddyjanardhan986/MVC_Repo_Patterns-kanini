using codefirstapproachday2.Models;
using codefirstapproachday2.Repository;
using Microsoft.AspNetCore.Mvc;

namespace codefirstapproachday2.Controllers
{
    public class AuthorController : Controller
    {
        //controller-Repository-interface
        private readonly AuthorRepository _authorrep;
        public AuthorController(AuthorRepository arp)
        {
            _authorrep = arp;
        }
        public async Task<IActionResult> Index()
        {
            IEnumerable<Author> authr =  await _authorrep.GetAll();
            return View(authr);
        }
        public async Task<IActionResult> Details(int id)
        {
            Author lsathurs = await _authorrep.GetById(id);
               return View(lsathurs);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)

        {
            Author lsathurs = await _authorrep.GetById(id);
            return View(lsathurs);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Author authr)
        {
            await _authorrep.Edit(id, authr);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Author newauth)
        {
            await _authorrep.Create(newauth);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            Author auth = await _authorrep.GetById(id);
            return View(auth);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(Author auth)
        {
            await _authorrep.Delete(auth);
            return RedirectToAction("Index");
        }
    }
}

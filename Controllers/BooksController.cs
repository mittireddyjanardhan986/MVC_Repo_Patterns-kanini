using codefirstapproachday2.Models;
using codefirstapproachday2.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace codefirstapproachday2.Controllers
{
    public class BooksController : Controller
    {
        private readonly BookRepository bookRepository;
        private readonly AuthorRepository author;
        public BooksController(BookRepository book,AuthorRepository auth)
        {
            bookRepository = book;
            author= auth;
        }
        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Index";
            IEnumerable<Book> books= await bookRepository.GetAll();
            return View(books);
        }
        public async Task<IActionResult> Details(int id)
        {
            ViewData["Title"] = "Details";
            Book book = await bookRepository.GetById(id);
            return View(book);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewData["Title"] = "Create";
            //ViewBag.AuthorId = new SelectList(_bookcontext.Authors.ToList(), "AuthorId", "AuthorName");
            ViewBag.AuthorId=new SelectList(await author.GetAll(),"AuthorId","AuthorName");
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Book book)
        {
            ViewData["Title"] = "Create";
            //ViewBag.AuthorId = new SelectList(_bookcontext.Authors.ToList(), "AuthorId", "AuthorName");
            //ViewData["AuthorId"]=new SelectList(_bookcontext.Authors.ToList(), "AuthorId", "AuthorName");
            ViewBag.AuthorId = new SelectList(await author.GetAll(), "AuthorId", "AuthorName");
            await bookRepository.Create(book);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            ViewData["Title"] = "Edit";
            Book book = await bookRepository.GetById(id);
            ViewBag.AuthorId = new SelectList(await author.GetAll(), "AuthorId", "AuthorName");
            return View(book);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Book book)
        {
            ViewData["Title"] = "Edit";
            //ViewBag.AuthorId = new SelectList(_bookcontext.Authors.ToList(), "AuthorId", "AuthorName");
            ViewBag.AuthorId = new SelectList(await author.GetAll(), "AuthorId", "AuthorName");
            await bookRepository.Edit(id, book);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            ViewData["Title"] = "Delete";
            Book book = await bookRepository.GetById(id);
            return View(book);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(Book book)
        {
            ViewData["Title"] = "Delete";
            await bookRepository.Delete(book);
            return RedirectToAction("Index");
        }
    }
}

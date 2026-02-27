using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniLib.Data;
using MiniLib.Models;

public class BooksController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _env;

    public BooksController(ApplicationDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    // 🔓 HERKESE AÇIK
    public IActionResult Index()
    {
        var books = _context.Books
            .Include(b => b.Author)
            .Include(b => b.Category)
            .ToList();

        return View(books);
    }

    // 🔒 LOGIN GEREKLİ
    [Authorize]
    public IActionResult Create()
    {
        ViewBag.Authors = _context.Authors.ToList();
        ViewBag.Categories = _context.Categories.ToList();
        return View();
    }

    // 🔒 LOGIN GEREKLİ
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Book book, IFormFile CoverImage)
    {
        if (ModelState.IsValid)
        {
            if (CoverImage != null)
            {
                var uploadPath = Path.Combine(_env.WebRootPath, "images/books");
                var fileName = Guid.NewGuid() + Path.GetExtension(CoverImage.FileName);
                var filePath = Path.Combine(uploadPath, fileName);

                using var stream = new FileStream(filePath, FileMode.Create);
                await CoverImage.CopyToAsync(stream);

                book.CoverImagePath = "/images/books/" + fileName;
            }

            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewBag.Authors = _context.Authors.ToList();
        ViewBag.Categories = _context.Categories.ToList();
        return View(book);
    }

    // 🔒 LOGIN GEREKLİ
    [Authorize]
    public IActionResult Edit(int id)
    {
        var book = _context.Books.Find(id);
        if (book == null) return NotFound();

        ViewBag.Authors = _context.Authors.ToList();
        ViewBag.Categories = _context.Categories.ToList();
        return View(book);
    }

    // 🔒 LOGIN GEREKLİ + FOTOĞRAF GÜNCELLEME
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Book book, IFormFile NewCoverImage)
    {
        var dbBook = _context.Books.Find(id);
        if (dbBook == null) return NotFound();

        if (ModelState.IsValid)
        {
            dbBook.Title = book.Title;
            dbBook.AuthorId = book.AuthorId;
            dbBook.CategoryId = book.CategoryId;
            dbBook.PublicationYear = book.PublicationYear;
            dbBook.Summary = book.Summary;

            if (NewCoverImage != null)
            {
                // Eski resmi sil
                if (!string.IsNullOrEmpty(dbBook.CoverImagePath))
                {
                    var oldPath = Path.Combine(_env.WebRootPath, dbBook.CoverImagePath.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }

                // Yeni resmi ekle
                var uploadPath = Path.Combine(_env.WebRootPath, "images/books");
                var fileName = Guid.NewGuid() + Path.GetExtension(NewCoverImage.FileName);
                var filePath = Path.Combine(uploadPath, fileName);

                using var stream = new FileStream(filePath, FileMode.Create);
                await NewCoverImage.CopyToAsync(stream);

                dbBook.CoverImagePath = "/images/books/" + fileName;
            }

            _context.Update(dbBook);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewBag.Authors = _context.Authors.ToList();
        ViewBag.Categories = _context.Categories.ToList();
        return View(book);
    }
}
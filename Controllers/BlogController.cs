using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimpleMVCApp.Data;
using SimpleMVCApp.Models;

namespace SimpleMVCApp.Controllers;

public class BlogController : Controller
{
    private readonly AppDbContext _db;

    public BlogController(AppDbContext db)
    {
        _db = db;
    }

    // GET /Blog
    public async Task<IActionResult> Index()
    {
        var posts = await _db.BlogPosts
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
        return View(posts);
    }

    // GET /Blog/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST /Blog/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BlogPost post)
    {
        if (!ModelState.IsValid)
            return View(post);

        post.CreatedAt = DateTime.UtcNow;
        _db.BlogPosts.Add(post);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // GET /Blog/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var post = await _db.BlogPosts.FindAsync(id);
        if (post == null) return NotFound();
        return View(post);
    }

    // POST /Blog/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var post = await _db.BlogPosts.FindAsync(id);
        if (post != null)
        {
            _db.BlogPosts.Remove(post);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}

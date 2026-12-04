using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Turdean_Stefan_Lab2.Models;

namespace Turdean_Stefan_Lab2.Pages.BookPages;

public class CreateModel : BookCategoriesPageModel
{
    private readonly Turdean_Stefan_Lab2Context _context;

    public CreateModel(Turdean_Stefan_Lab2Context context)
    {
        _context = context;
    }

    public IActionResult OnGet()
    {
        ViewData["PublisherID"] = new SelectList(
            _context.Set<Publisher>(), "ID", "PublisherName");

        var authors = _context.Author.Select(a => new
        {
            a.ID,
            FullName = a.FirstName + " " + a.LastName
        }).ToList();

        ViewData["AuthorID"] = new SelectList(authors, "ID", "FullName");

        var book = new Book();
        book.BookCategories = new List<BookCategory>();

        PopulateAssignedCategoryData(_context, book);

        return Page();
    }

    [BindProperty]
    public Book Book { get; set; } = default!;

    // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync(string[] selectedCategories)
    {
        Book.BookCategories = new List<BookCategory>();

        if (selectedCategories != null)
        {
            foreach (var cat in selectedCategories)
            {
                Book.BookCategories.Add(new BookCategory
                {
                    CategoryID = int.Parse(cat)
                });
            }
        }

        if (!ModelState.IsValid)
        {
            ViewData["PublisherID"] = new SelectList(
                _context.Set<Publisher>(), "ID", "PublisherName", Book.PublisherID);

            var authors = _context.Author.Select(a => new
            {
                a.ID,
                FullName = a.FirstName + " " + a.LastName
            }).ToList();

            ViewData["AuthorID"] = new SelectList(authors, "ID", "FullName");

            PopulateAssignedCategoryData(_context, Book);

            return Page();
        }

        _context.Book.Add(Book);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}

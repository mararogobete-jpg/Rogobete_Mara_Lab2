using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Rogobete_Mara_Lab2.Data;
using Rogobete_Mara_Lab2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Rogobete_Mara_Lab2.Pages.Books
{
    [Authorize(Roles = "Admin")]
    public class DetailsModel : PageModel
    {
        private readonly Rogobete_Mara_Lab2.Data.Rogobete_Mara_Lab2Context _context;

        public DetailsModel(Rogobete_Mara_Lab2.Data.Rogobete_Mara_Lab2Context context)
        {
            _context = context;
        }

        public Book Book { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Book = await _context.Book
        .Include(b => b.Author)                 // 1. Adaugă Autorul
        .Include(b => b.BookCategories)         // 2. Adaugă tabela de joncțiune
            .ThenInclude(bc => bc.Category)     // 3. Adaugă Categoria din tabela de joncțiune
        .AsNoTracking() // Bună practică pentru paginile de citire (read-only)
        .FirstOrDefaultAsync(m => m.ID == id);

            //var book = await _context.Book.FirstOrDefaultAsync(m => m.ID == id);


            if (Book == null)
            {
                return NotFound();
            }
            //else
            //{
            //    Book = book;
            //}

            return Page();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Rogobete_Mara_Lab2.Data;
using Rogobete_Mara_Lab2.Models;
using Rogobete_Mara_Lab2.Models.ViewModels;

namespace Rogobete_Mara_Lab2.Pages.Categories
{
    public class IndexModel : PageModel
    {
        private readonly Rogobete_Mara_Lab2.Data.Rogobete_Mara_Lab2Context _context;

        public IndexModel(Rogobete_Mara_Lab2.Data.Rogobete_Mara_Lab2Context context)
        {
            _context = context;
        }

        public IList<Category> Category { get;set; } = default!;

        public CategoryIndexData CategoryData { get; set; }
        public int CategoryID { get; set; }
        public int BookID { get; set; }

        public async Task OnGetAsync(int? id, int? bookID)
        {
            CategoryData = new CategoryIndexData();

            // 1. Încărcăm Categoriile și le includem în tabela de joncțiune 'BookCategories'
            // Apoi, din 'BookCategories', includem 'Book'
            // Apoi, din 'Book', includem 'Author'
            CategoryData.Categories = await _context.Category
                .Include(c => c.BookCategories) // CORESIREA 1: Include tabela de joncțiune
                    .ThenInclude(bc => bc.Book) // CORESIREA 2: Din joncțiune, include Cartea
                        .ThenInclude(b => b.Author) // CORESIREA 3: Din Carte, include Autorul
                .OrderBy(i => i.CategoryName)
                .ToListAsync();

            // 2. Când un ID este selectat, găsim categoria
            if (id != null)
            {
                CategoryID = id.Value;
                Category category = CategoryData.Categories
                    .Where(i => i.ID == id.Value).Single();

                // 3. Populam lista de cărți selectând 'Book' din tabela de joncțiune
                // (similar cu logica de la Books/Index)
                CategoryData.Books = category.BookCategories.Select(bc => bc.Book); // CORESIREA 4
            }
        }


        //public async Task OnGetAsync(int? id, int? bookID)
        //{
        //    CategoryData = new CategoryIndexData();
        //    CategoryData.Categories = await _context.Category
        //        .Include(i => i.Books)
        //        .ThenInclude(c => c.Author)
        //        .OrderBy(i => i.CategoryName)
        //        .ToListAsync();

        //    if (id != null)
        //    {
        //        CategoryID = id.Value;
        //        Category category = CategoryData.Categories
        //            .Where(i => i.ID == id.Value).Single();
        //        CategoryData.Books = category.Books;
        //    }
        //}
    }
}

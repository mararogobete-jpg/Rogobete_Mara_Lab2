using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Rogobete_Mara_Lab2.Models;

namespace Rogobete_Mara_Lab2.Data
{
    public class Rogobete_Mara_Lab2Context : DbContext
    {
        public Rogobete_Mara_Lab2Context (DbContextOptions<Rogobete_Mara_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Rogobete_Mara_Lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Rogobete_Mara_Lab2.Models.Publisher> Publisher { get; set; } = default!;
        public DbSet<Rogobete_Mara_Lab2.Models.Author> Author { get; set; } = default!;
        public DbSet<Rogobete_Mara_Lab2.Models.BookCategory> BookCategory { get; set; } = default!;
        public DbSet<Rogobete_Mara_Lab2.Models.Category> Category { get; set; } = default!;

        // added plural aliases so both `_context.Authors` and `_context.Author` compile
        public DbSet<Rogobete_Mara_Lab2.Models.Book> Books { get; set; } = default!;
        public DbSet<Rogobete_Mara_Lab2.Models.Publisher> Publishers { get; set; } = default!;
        public DbSet<Rogobete_Mara_Lab2.Models.Author> Authors { get; set; } = default!;
        public DbSet<Rogobete_Mara_Lab2.Models.BookCategory> BookCategories { get; set; } = default!;
        public DbSet<Rogobete_Mara_Lab2.Models.Category> Categories { get; set; } = default!;
        public DbSet<Rogobete_Mara_Lab2.Models.Member> Member { get; set; } = default!;
        public DbSet<Rogobete_Mara_Lab2.Models.Borrowing> Borrowing { get; set; } = default!;
    }
}


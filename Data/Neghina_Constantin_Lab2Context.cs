using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Neghina_Constantin_Lab2.Models;

namespace Neghina_Constantin_Lab2.Data
{
    public class Neghina_Constantin_Lab2Context : DbContext
    {
        public Neghina_Constantin_Lab2Context (DbContextOptions<Neghina_Constantin_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Neghina_Constantin_Lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Neghina_Constantin_Lab2.Models.Customer> Customer { get; set; } = default!;
        public DbSet<Neghina_Constantin_Lab2.Models.Genre> Genre { get; set; } = default!;
        public DbSet<Neghina_Constantin_Lab2.Models.Author> Author { get; set; } = default!;
        public DbSet<Neghina_Constantin_Lab2.Models.Order> Order { get; set; } = default!;
    }
}

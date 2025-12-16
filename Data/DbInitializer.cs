using Microsoft.EntityFrameworkCore;
using Neghina_Constantin_Lab2.Models;

namespace Neghina_Constantin_Lab2.Data
{

    public static class DbInitializer
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new Neghina_Constantin_Lab2Context
                (serviceProvider.GetRequiredService
                <DbContextOptions<Neghina_Constantin_Lab2Context>>()))
            {
                if (context.Book.Any())
                {
                    return;
                }

                var sadoveanu = new Author { FirstName = "Mihail", LastName = "Sadoveanu" };
                var calinescu = new Author { FirstName = "George", LastName = "Calinescu" };
                var eliade = new Author { FirstName = "Mircea", LastName = "Eliade" };

                context.Author.AddRange(sadoveanu, calinescu, eliade);

                var roman = new Genre { Name = "Roman" };
                var nuvela = new Genre { Name = "Nuvela" };
                var poezie = new Genre { Name = "Poezie" };

                context.Genre.AddRange(roman, nuvela, poezie);

                context.Book.AddRange(
                    new Book { Title = "Baltagul", Author = sadoveanu, Genre= roman, Price = Decimal.Parse("22") },
                    new Book { Title = "Enigma Otiliei", Author = calinescu, Genre = roman, Price = Decimal.Parse("18") },
                    new Book { Title = "Maytrei", Author = eliade, Genre = roman, Price = Decimal.Parse("27") });

                context.Genre.AddRange(
                    new Genre { Name = "Roman" },
                    new Genre { Name = "Nuvela" },
                    new Genre { Name = "Poezie" }
                    );
                context.Customer.AddRange(
                    new Customer { Name = "Popescu Marcela", Address = "Str. Plopilor, nr 24", BirthDate = DateTime.Parse("1979-09-01") },
                    new Customer { Name = "Mihailescu Cornel", Address = "Str. bucuresti, nr 45, ap. 2", BirthDate = DateTime.Parse("1969-07-08") }
                    );
                context.SaveChanges();
            }

        }

    }
} 
using System.Threading.Tasks;
using Library.BLL.Dtos.AuthorDtos;
using Library.BLL.Dtos.BookDtos;
using Library.BLL.Interfaces;
using Library.BLL.Profiles;
using Library.BLL.Services;
using Library.DAL.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens.Experimental;

namespace Library.PL
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var serviceCollection = new ServiceCollection();
            serviceCollection.AddDbContext<LibraryDbContext>(options =>
                options.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=LibraryDb;Trusted_Connection=True;TrustServerCertificate=True;")
            );
            serviceCollection.AddLogging();
            serviceCollection.AddAutoMapper(options =>
            {
                options.AddProfile<MapperProfile>();
            });
            serviceCollection.AddScoped<IAuthorService, AuthorService>();
            serviceCollection.AddScoped<IBookService, BookService>();
            var serviceProvider = serviceCollection.BuildServiceProvider();
            var authorService = serviceProvider.GetService<IAuthorService>();
            var bookService = serviceProvider.GetService<IBookService>();

            //var author = await authorService.GetAuthorByIdAsync(1);
            //Console.WriteLine($"Author: {author.FullName}, BirthDate: {author.BirthDate}, Country: {author.Country}");

            //var books = await bookService.GetAllBooksAsync();
            //foreach (var book in books)
            //{
            //    Console.WriteLine($"Book: {book.Title}, PublicationDate: {book.PublishYear}, Author: {book.AuthorFullName}");
            //}

            //var createdto= new AuthorCreateDto
            //{
            //    FullName = "Jane Austen",
            //    BirthDate = new DateTime(1775, 12, 16),
            //    Country = "United Kingdom"
            //};
            //await authorService.AddAuthorAsync(createdto);
            //Console.WriteLine("Author added successfully.");

            //var createdto=new BookCreateDto
            //{
            //    Title = "Pride and Prejudice",
            //    PublishYear = 1813,
            //    Price= 9.99m,
            //    AuthorId = 4
            //};
            //await bookService.AddBookAsync(createdto);
            //Console.WriteLine("Book added successfully.");

            //var updateAuthorDto = new AuthorUpdateDto
            //{
            //    FullName = "Jane Austen Updated",
            //    BirthDate = new DateTime(1775, 12, 16),
            //    Country = "United Kingdom",
            //    Id= 4
            //};
            //await authorService.UpdateAuthorAsync(4, updateAuthorDto);
            //Console.WriteLine("Author updated successfully.");
            //    var updateBookDto = new BookUpdateDto
            //    {
            //        Title = "Pride and Prejudice Updated",
            //        PublishYear = 1813,
            //        Price = 9.99m,
            //        AuthorId = 4,
            //        Id= 4
            //    };
            //    await bookService.UpdateBookAsync(4, updateBookDto);
            //    Console.WriteLine("Book updated successfully.");


            //await authorService.RemoveAuthorAsync(4);
            // Console.WriteLine("Author removed successfully.");
            //await bookService.RemoveBookAsync(3);
            //Console.WriteLine("Book removed successfully.");
        }
    }
}

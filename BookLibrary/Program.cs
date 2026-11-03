using BookLibrary.DTOs;
using BookLibrary.Factories;
using BookLibrary.Models;
using BookLibrary.Services;
using BookLibrary.UI;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using Serilog.Templates;

namespace BookLibrary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Log.Logger = new LoggerConfiguration()
                .WriteTo.Console(new ExpressionTemplate(
                   "{@t:HH:mm:ss} " +
            "{#if @l = 'Information'}\u001b[32m[INF]\u001b[0m" +
            "{#else if @l = 'Warning'}\u001b[33m[WRN]\u001b[0m" +
            "{#else if @l = 'Error'}\u001b[31m[ERR]\u001b[0m" +
            "{#else if @l = 'Fatal'}\u001b[35m[FTL]\u001b[0m" +
            "{#else}[{@l}]{#end} " +
            "{@m}\n"))
                .WriteTo.File(Path.Combine("Logs", "app.log"))
                .CreateLogger();

            ServiceCollection services = new ServiceCollection();

            services.AddLogging(builder =>
            {
                builder.AddSerilog(Log.Logger);
            });

            services.AddSingleton<IFactory<Book, BookDto>, BookFactory>();

            services.AddSingleton<IStorage<Book>>(serviceProvider =>
                new JsonStorage<Book, BookDto>(
                    Path.Combine("Data", "books.json"),
                    serviceProvider.GetRequiredService<IFactory<Book, BookDto>>()));

            services.AddSingleton<IFactory<BookCopy, BookCopyDto>, BookCopyFactory>();

            services.AddSingleton<IStorage<BookCopy>>(serviceProvider =>
                new JsonStorage<BookCopy, BookCopyDto>(
                    Path.Combine("Data", "bookCopies.json"),
                    serviceProvider.GetRequiredService<IFactory<BookCopy, BookCopyDto>>()));

            services.AddSingleton<IFactory<BookLoan, BookLoanDto>, BookLoanFactory>();

            services.AddSingleton<IStorage<BookLoan>>(serviceProvider =>
                new JsonStorage<BookLoan, BookLoanDto>(
                    Path.Combine("Data", "bookLoans.json"),
                    serviceProvider.GetRequiredService<IFactory<BookLoan, BookLoanDto>>()));

            services.AddSingleton<IFactory<Member, MemberDto>, MemberFactory>();

            services.AddSingleton<IStorage<Member>>(serviceProvider =>
                new JsonStorage<Member, MemberDto>(
                    Path.Combine("Data", "members.json"),
                    serviceProvider.GetRequiredService<IFactory<Member, MemberDto>>()));

            services.AddSingleton<ILibrary, Library>();
            services.AddSingleton<BookCatalog>();
            services.AddSingleton<LoanService>();
            services.AddSingleton<MemberService>();

            services.AddSingleton<ConsoleMenu>();

            ServiceProvider serviceProvider = services.BuildServiceProvider();


            try
            {
                ILibrary library = serviceProvider.GetRequiredService<ILibrary>();

                ConsoleMenu consoleMenu = serviceProvider.GetRequiredService<ConsoleMenu>();

                consoleMenu.Run();

                foreach (Book book in library.GetAllBooks())
                {
                    Console.WriteLine($"ID: {book.Id}, Title: {book.Title}, Author: {book.Author}");
                }

                library.SaveLibrary();

                
            }
            catch (StorageException ex)
            {

                Console.WriteLine(
                    "The library couldn't be loaded or saved. The data file may be corrupted.");
            }
        }
    }  
}

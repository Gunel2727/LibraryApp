using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using Library.BLL.Dtos.BookDtos;
using Library.BLL.Interfaces;
using Library.DAL.Data;
using Library.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Library.BLL.Services
{
    public class BookService(LibraryDbContext context, IMapper mapper) : IBookService
    {
        public async Task AddBookAsync(BookCreateDto bookCreateDto)
        {
            var existingBook =await  context.Books.FirstOrDefaultAsync(b => b.Title == bookCreateDto.Title);
            if (existingBook != null)
            {
                throw new InvalidOperationException($"A book with the title '{bookCreateDto.Title}' already exists.");
            }
            var existingAuthor=await context.Authors.FirstOrDefaultAsync(a => a.Id == bookCreateDto.AuthorId);
            if (existingAuthor == null)
            {
                throw new InvalidOperationException($"Author with Id '{bookCreateDto.AuthorId}' does not exist.");
            }
            var book=mapper.Map<Book>(bookCreateDto);
            await context.Books.AddAsync(book);
            await context.SaveChangesAsync();

        }

        public async Task<List<BookReturnDto>> GetAllBooksAsync()
        {
           var books= await context.Books.Include(b=>b.Author).ToListAsync();
           return mapper.Map<List<BookReturnDto>>(books);

        }

        public async Task RemoveBookAsync(int id)
        {
            var existingBook =await context.Books.FindAsync(id);
            if (existingBook == null)
            {
                throw new KeyNotFoundException("Book not found.");
            }
            context.Books.Remove(existingBook);
            await context.SaveChangesAsync();
        }

        public async Task UpdateBookAsync(int id, BookUpdateDto bookUpdateDto)
        {
            if(id!= bookUpdateDto.Id)
            {
                throw new ArgumentException("Id mismatch between route and body.");
            }
            var existingBook = await context.Books.FindAsync(id);
            if (existingBook == null)
            {
                throw new KeyNotFoundException("Book not found.");
            }
            if(await context.Books.AnyAsync(b=>b.Title== bookUpdateDto.Title && b.Id!=id))
            {
                throw new InvalidOperationException($"A book with the title '{bookUpdateDto.Title}' already exists.");
            }
            mapper.Map(bookUpdateDto, existingBook);
            await context.SaveChangesAsync();
        }
        
    }
}

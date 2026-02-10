using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using Library.BLL.Dtos.AuthorDtos;
using Library.BLL.Interfaces;
using Library.DAL.Data;
using Library.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Library.BLL.Services
{
    public class AuthorService(LibraryDbContext context, IMapper mapper) : IAuthorService
    {
        public async Task AddAuthorAsync(AuthorCreateDto authorCreateDto)
        {
            var existingAuthor = await context.Authors.AnyAsync(a => a.FullName.ToLower() == authorCreateDto.FullName.ToLower());
            if (existingAuthor)
            {
                throw new InvalidOperationException("An author with the same name already exists.");
            }
            var author = mapper.Map<Author>(authorCreateDto);
            await context.Authors.AddAsync(author);
            await context.SaveChangesAsync();
        }

        public async Task<List<AuthorReturnDto>> GetAllAuthorsAsync()
        {
            var authors=await context.Authors.Include(a => a.Books).ToListAsync();
            return mapper.Map<List<AuthorReturnDto>>(authors);
        }

        public async Task<AuthorReturnDto> GetAuthorByIdAsync(int id)
        {
           var existingAuthor = await context.Authors.Include(a => a.Books).FirstOrDefaultAsync(a => a.Id == id);
            if (existingAuthor == null)
            {
                throw new KeyNotFoundException("Author not found.");
            }
            return mapper.Map<AuthorReturnDto>(existingAuthor);
        }

        public async Task RemoveAuthorAsync(int id)
        {
            var existingAuthor = await context.Authors.FindAsync(id);
            if(existingAuthor == null)
            {
                throw new KeyNotFoundException("Author not found.");
            }
            context.Authors.Remove(existingAuthor);
            await context.SaveChangesAsync();
        }

        public async Task UpdateAuthorAsync(int id, AuthorUpdateDto authorUpdateDto)
        {
            if (id != authorUpdateDto.Id)
            {
                throw new ArgumentException("Author ID mismatch.");
            }
            var existingAuthor = await context.Authors.FindAsync(id);
            if (existingAuthor == null)
            {
                throw new KeyNotFoundException("Author not found.");
            }
            if (await context.Authors.AnyAsync(a => a.FullName == authorUpdateDto.FullName && a.Id != id))
            {
                throw new Exception("Menu item with the same name already exists");
            }
            mapper.Map(authorUpdateDto, existingAuthor);
            await context.SaveChangesAsync();
        }
    }

}

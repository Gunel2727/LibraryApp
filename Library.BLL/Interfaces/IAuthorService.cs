using System;
using System.Collections.Generic;
using System.Text;
using Library.BLL.Dtos.AuthorDtos;

namespace Library.BLL.Interfaces
{
    public interface IAuthorService
    {
        Task AddAuthorAsync(AuthorCreateDto authorCreateDto);
        Task <List<AuthorReturnDto>> GetAllAuthorsAsync();
        Task RemoveAuthorAsync(int id);
         Task UpdateAuthorAsync(int id, AuthorUpdateDto authorUpdateDto);
        Task <AuthorReturnDto> GetAuthorByIdAsync(int id);
    }
}

using System;
using System.Collections.Generic;
using System.Text;
using Library.BLL.Dtos.BookDtos;

namespace Library.BLL.Interfaces
{
    public interface IBookService
    {
        Task AddBookAsync(BookCreateDto bookCreateDto);
            Task <List<BookReturnDto>> GetAllBooksAsync();
            Task RemoveBookAsync(int id);
            Task UpdateBookAsync(int id, BookUpdateDto bookUpdateDto);
            
    }
}

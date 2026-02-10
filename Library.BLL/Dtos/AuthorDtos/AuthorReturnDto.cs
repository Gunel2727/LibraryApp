using System;
using System.Collections.Generic;
using System.Text;
using Library.DAL.Models;

namespace Library.BLL.Dtos.AuthorDtos
{
    public class AuthorReturnDto
    {
        public string FullName { get; set; } = null!;
        public DateTime BirthDate { get; set; }
        public string Country { get; set; } = null!;
        public List<Book> Books { get; set; } = new List<Book>();
       
    }
}

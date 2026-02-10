using System;
using System.Collections.Generic;
using System.Text;

namespace Library.BLL.Dtos.AuthorDtos
{
    public class AuthorUpdateDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public DateTime BirthDate { get; set; }
        public string Country { get; set; } = null!;
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Library.DAL.Models
{
    public class Author:BaseEntity
    {
        public string FullName { get; set; } = null!;
        public DateTime BirthDate { get; set; }
        public string Country { get; set; } = null!;
        public List<Book> Books { get; set; } = new List<Book>();
    }
}

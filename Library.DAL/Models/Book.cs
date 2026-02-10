using System;
using System.Collections.Generic;
using System.Text;

namespace Library.DAL.Models
{
    public class Book:BaseEntity
    {
        public string Title { get; set; } = null!;
        public int PublishYear { get; set; }
        public decimal Price { get; set; }
        public int AuthorId { get; set; }
        public Author Author { get; set; } = null!;
    }
}

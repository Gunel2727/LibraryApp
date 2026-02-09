using System;
using System.Collections.Generic;
using System.Text;

namespace Library.DAL.Models
{
    public class Book
    {
        public int Id { get; set; }          
        public string Title { get; set; } 
        public int PublishYear { get; set; }
        public decimal Price { get; set; }
    }
}

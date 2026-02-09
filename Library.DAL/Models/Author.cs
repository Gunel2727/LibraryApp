using System;
using System.Collections.Generic;
using System.Text;

namespace Library.DAL.Models
{
    public class Author
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public DateTime BirthDate { get; set; }
        public string Country { get; set; }
    }
}

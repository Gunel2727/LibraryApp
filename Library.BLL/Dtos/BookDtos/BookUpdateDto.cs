using System;
using System.Collections.Generic;
using System.Text;

namespace Library.BLL.Dtos.BookDtos
{
    public class BookUpdateDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public int PublishYear { get; set; }
        public decimal Price { get; set; }
        public int AuthorId { get; set; }
    }
}

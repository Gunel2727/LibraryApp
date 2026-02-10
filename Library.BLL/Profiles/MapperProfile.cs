using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using Library.BLL.Dtos.AuthorDtos;
using Library.BLL.Dtos.BookDtos;
using Library.DAL.Models;

namespace Library.BLL.Profiles
{
    public class MapperProfile:Profile
    {
        public MapperProfile()
        {
            CreateMap<Book,BookReturnDto>();
            CreateMap<BookCreateDto,Book>();
            CreateMap<BookUpdateDto,Book>();

            CreateMap<Author, AuthorReturnDto>();
            CreateMap<AuthorCreateDto, Author>();
            CreateMap<AuthorUpdateDto, Author>();
        }

    }
}

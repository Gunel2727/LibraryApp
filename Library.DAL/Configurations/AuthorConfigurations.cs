using System;
using System.Collections.Generic;
using System.Text;
using Library.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Library.DAL.Configurations
{
    public class AuthorConfigurations : IEntityTypeConfiguration<Author>
    {
        public void Configure(EntityTypeBuilder<Author> builder)
        {
           builder.ToTable("Authors");
           builder.HasKey(a => a.Id);
              builder.Property(a => a.FullName)
                .IsRequired()
                .HasMaxLength(100);
            builder.Property(a => a.BirthDate)
                .IsRequired();
                builder.Property(a => a.Country)
                .IsRequired()
                .HasMaxLength(50);
                builder.HasMany(a => a.Books)
                .WithOne(b => b.Author)
                .HasForeignKey(b => b.AuthorId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasData(
                new Author { Id = 1, FullName = "J.K. Rowling", BirthDate = new DateTime(1965, 7, 31), Country = "United Kingdom" },
                new Author { Id = 2, FullName = "George R.R. Martin", BirthDate = new DateTime(1948, 9, 20), Country = "United States" },
                new Author { Id = 3, FullName = "Agatha Christie", BirthDate = new DateTime(1890, 9, 15), Country = "United Kingdom" }
            );
        }
    }
}

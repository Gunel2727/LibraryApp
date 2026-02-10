using System;
using System.Collections.Generic;
using System.Text;
using Library.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Library.DAL.Configurations
{
    public class BookConfigurations : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.ToTable("Books");
            builder.HasKey(b => b.Id);
            builder.Property(b => b.Title)
                .IsRequired()
                .HasMaxLength(200);
            builder.Property(b => b.PublishYear)
                .IsRequired();
            builder.Property(b => b.Price)
                .IsRequired()
                .HasColumnType("decimal(18,2)");
            builder.HasOne(b => b.Author)
                .WithMany(a => a.Books)
                .HasForeignKey(b => b.AuthorId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasData(
                new Book { Id = 1, Title = "The Great Gatsby", PublishYear = 1925, Price = 10.99m, AuthorId = 1 },
                new Book { Id = 2, Title = "To Kill a Mockingbird", PublishYear = 1960, Price = 12.99m, AuthorId = 2 },
                new Book { Id = 3, Title = "1984", PublishYear = 1949, Price = 9.99m, AuthorId = 3 }
            );
        }
    }
}

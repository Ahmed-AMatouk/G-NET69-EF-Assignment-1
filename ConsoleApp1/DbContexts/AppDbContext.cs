using ConsoleApp1.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.DbContexts
{
    public class AppDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder OptionsBuilder)
        {
            OptionsBuilder.UseSqlServer("Server:.;DataBase:bookstore;Trusted_Connection=True;TrustServerCertificate=True;");
        }
        DbSet<Book> Books;
        DbSet<Author> Authors;
        DbSet<Category> Categories;


    }
}

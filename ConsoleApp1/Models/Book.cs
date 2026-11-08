using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ConsoleApp1.Models
{
    internal class Book
    {
        [Key]
        public int BookId { get; set; }
        public string title { get; set; }
        public int ISPN_Number { get; set; }
        public decimal price { get; set; }
        public int NumOfPages { get; set; }
        public string Published_Year { get; set; }
        public string? Status { get; set; }
    }
}

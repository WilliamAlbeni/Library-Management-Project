using LibraryManagementApi.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs
{
    public class BookDto
    {
        [MaxLength(200)]
        public string Title { get; set; }
        public int PublishYear { get; set; }

        [Range(0, double.MaxValue)]
        public double Price { get; set; }
        public int CategoryId { get; set; }
        public int AuthorId { get; set; }

        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }
    }
}

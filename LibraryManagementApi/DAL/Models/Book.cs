namespace LibraryManagementApi.Models
{
    public class Book
    {
        public int Id { get; set; }

        [MaxLength(200)]
        public string Title { get; set; }
        public int PublishYear { get; set; }

        [Range(0, double.MaxValue)]
        public double Price { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }
        public int AuthorId { get; set; }
        public Author Author { get; set; }

        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }
    }
}

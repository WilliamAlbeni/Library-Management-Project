namespace LibraryManagementApi.Models
{
    public class Author
    {
        public int Id { get; set; }

        [MaxLength(100)]
        public string FullName { get; set; }
        public string Country { get; set; }
    }
}

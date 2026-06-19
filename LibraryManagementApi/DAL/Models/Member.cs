namespace LibraryManagementApi.Models
{
    public class Member
    {
        public int Id { get; set; }

        [MaxLength(100)]
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
    }
}

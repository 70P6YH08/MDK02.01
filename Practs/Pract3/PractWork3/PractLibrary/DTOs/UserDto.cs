namespace PractLibrary.DTOs
{
    public class UserDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string UserRole { get; set; } = null!;
        public string Login { get; set; } = null!;
    }
}



using lms_Project.Enum;

namespace lms_Project.Models
{
    public class User
    {
        public int Id { get; set; }
        public required string FullName { get; set; }
        public required string Email { get; set; }   
        public required string Password { get; set; }
        public Roles Roles { get; set; }

    }
}

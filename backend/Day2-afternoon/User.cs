using System.ComponentModel.DataAnnotations;

namespace Day2_afternoon
{
    public class User
    {
        public int Id { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        // Stores salted+hashed password
        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        public ICollection<Todo> Todos { get; set; } = new List<Todo>();
    }
}

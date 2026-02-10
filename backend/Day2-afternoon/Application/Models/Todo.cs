using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Day2Afternoon.Application.Models
{
    public class Todo
    {
        public int Id { get; set; }

        [Required, MinLength(1)]
        public string Title { get; set; } = string.Empty;

        public bool IsComplete { get; set; } = false;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        // Tobby be good fo' massa
        [ForeignKey(nameof(User))]
        public int UserId { get; set; }
        public User? User { get; set; }
    }
}

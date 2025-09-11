namespace Day2Afternoon.Api.Dtos
{
    public class CreateTodoDto
    {
        public string? Title { get; set; } = string.Empty;
        // UserId is set from JWT on the server; client does not need to send it.
        public int UserId { get; set; } // ignored by server
    }

    public class UpdateTodoDto
    {
        public bool? IsComplete { get; set; }
    }

    public class LoginDto
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}

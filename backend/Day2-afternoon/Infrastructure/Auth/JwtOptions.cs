namespace Day2Afternoon.Infrastructure.Auth
{
    public class JwtOptions
    {
        public string Key { get; set; } = "";
        public string Issuer { get; set; } = "todo-api";
    }
}

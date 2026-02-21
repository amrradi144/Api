namespace App.Application.DTOs
{
    public class AuthResponseDto
    {
        public string Email { get; set; }
        public string UserName { get; set; }
        public string Token { get; set; }
        public List<string> Roles { get; set; }
        public DateTime ExpireOn { get; set; }
    }
}


namespace SmartHospitalSystem.Core.DTOs
{
    public class AuthResponseDto
    {
        public bool IsAuthSuccessful { get; set; }
        public string Token { get; set; }
        public string? ErrorMessage { get; set; }

        public string UserId { get; set; }
        public string Email { get; set; }
    }
}

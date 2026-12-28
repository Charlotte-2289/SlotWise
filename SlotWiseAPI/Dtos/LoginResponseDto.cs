namespace SlotWiseAPI.Dtos
{
    public class LoginResponseDto
    {
        public string Token { get; set; } = string.Empty;

        public UserResponse User { get; set; } = null!;
    }
}

namespace B0626_Mannan_Baig_Innovaxel_Backend_Developer.DTO
{
    public class RegisterUserDto
    {
        public string UserName { get; set; } = string.Empty;
        public int EventId { get; set; }
    }

    public class CancelRegistrationDto
    {
        public string UserName { get; set; } = string.Empty;
        public int EventId { get; set; }
    }
}

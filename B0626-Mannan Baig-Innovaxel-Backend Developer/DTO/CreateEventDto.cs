namespace B0626_Mannan_Baig_Innovaxel_Backend_Developer.DTO
{
    public class CreateEventDto
    {
        public string Name { get; set; } = string.Empty;
        public int TotalSeats { get; set; }
        public DateTime EventDate { get; set; }
    }

    public class EventDisplayDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int TotalSeats { get; set; }
        public DateTime EventDate { get; set; }
        public int TotalRegistrations { get; set; }
        public int AvailableSeats { get; set; }
    }
}

namespace Booking.API.Dtos.Home;

public class HomeDto
{
    public string HomeId { get; set; } = default!;
    public string HomeName { get; set; } = default!;
    public HashSet<string> AvailableSlots { get; set; } = new();
}

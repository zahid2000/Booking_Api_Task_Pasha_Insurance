namespace Booking.API.Dtos.Home;

public class AvailableHomeResponse
{
    public string Status { get; set; } = "OK";
    public List<HomeDto> Homes { get; set; } = new();
}

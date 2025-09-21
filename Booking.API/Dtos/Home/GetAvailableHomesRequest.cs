namespace Booking.API.Dtos.Home;

public class GetAvailableHomesRequest
{
    public string StartDate { get; set; } = string.Empty;
    public string EndDate { get; set; } = string.Empty;
}

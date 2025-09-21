using Booking.API.Dtos.Home;

namespace Booking.API.Services.Interfaces;

public interface IHomeService
{
    ValueTask<List<HomeDto>> GetAvailableHomesAsync(
        GetAvailableHomesRequest request,
        CancellationToken cancellationToken);
}


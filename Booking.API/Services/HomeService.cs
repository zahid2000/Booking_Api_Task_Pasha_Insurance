using Booking.API.Data;
using Booking.API.Services.Interfaces;
using System.Diagnostics;
using System.Collections.Concurrent;
using Booking.API.Dtos.Home;

namespace Booking.API.Services
{
    public class HomeService : IHomeService
    {
        private readonly ILogger<HomeService> _logger;
        private static readonly ConcurrentDictionary<string, HashSet<DateOnly>> _dateRangeCache = new();
        private static readonly object _cacheLock = new object();

        public HomeService(ILogger<HomeService> logger)
        {
            _logger = logger;
        }

        public async ValueTask<List<HomeDto>> GetAvailableHomesAsync(GetAvailableHomesRequest request, CancellationToken cancellationToken)
        {
            var stopwatch = Stopwatch.StartNew();

            try
            {
                var startDate = DateOnly.Parse(request.StartDate);
                var endDate = DateOnly.Parse(request.EndDate);

                var dateRange = GetOrCreateDateRange(startDate, endDate);

                if (InMemoryHomeData.Homes.IsEmpty)
                {
                    _logger.LogWarning("No homes available in memory");
                    return new List<HomeDto>();
                }

                var availableHomes = await Task.Run(() =>
                {
                    return InMemoryHomeData.Homes.Values
                        .AsParallel()
                        .WithCancellation(cancellationToken)
                        .WithDegreeOfParallelism(Environment.ProcessorCount)
                        .Where(home => IsHomeAvailableForDateRange(home, dateRange))
                        .Select(home => CreateHomeDto(home, dateRange))
                        .OrderBy(h => h.HomeId)
                        .ToList();
                }, cancellationToken);

                stopwatch.Stop();
                _logger.LogInformation("Filtered {Count} homes from {TotalHomes} total homes in {Ms}ms for range {StartDate} to {EndDate}",
                    availableHomes.Count, InMemoryHomeData.Homes.Count, stopwatch.ElapsedMilliseconds, request.StartDate, request.EndDate);

                return availableHomes;
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("Operation was cancelled for date range {StartDate} to {EndDate}", request.StartDate, request.EndDate);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while filtering homes for date range {StartDate} to {EndDate}", request.StartDate, request.EndDate);
                throw;
            }
        }

        private static HashSet<DateOnly> GetOrCreateDateRange(DateOnly startDate, DateOnly endDate)
        {
            var cacheKey = $"{startDate:yyyy-MM-dd}_{endDate:yyyy-MM-dd}";

            return _dateRangeCache.GetOrAdd(cacheKey, _ =>
            {
                var range = new HashSet<DateOnly>();
                var currentDate = startDate;

                while (currentDate <= endDate)
                {
                    range.Add(currentDate);
                    currentDate = currentDate.AddDays(1);
                }

                return range;
            });
        }

        private static bool IsHomeAvailableForDateRange(Entities.Home home, HashSet<DateOnly> dateRange)
        {
            return dateRange.IsSubsetOf(home.AvailableSlots);
        }

        private static HomeDto CreateHomeDto(Entities.Home home, HashSet<DateOnly> dateRange)
        {
            return new HomeDto
            {
                HomeId = home.HomeId,
                HomeName = home.HomeName,
                AvailableSlots = dateRange.Select(d => d.ToString("yyyy-MM-dd")).ToHashSet()
            };
        }

        public static void ClearDateRangeCache()
        {
            lock (_cacheLock)
            {
                _dateRangeCache.Clear();
            }
        }

        public static int GetCacheSize()
        {
            return _dateRangeCache.Count;
        }
    }
}

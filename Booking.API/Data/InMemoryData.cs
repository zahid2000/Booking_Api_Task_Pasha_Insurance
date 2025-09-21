using Booking.API.Entities;
using System.Collections.Concurrent;

namespace Booking.API.Data;

public static class InMemoryHomeData
{
    public static ConcurrentDictionary<string, Home> Homes = new();

    static InMemoryHomeData()
    {
        // Home 1 - Available for October 15-17
        Homes.TryAdd("123", new Home
        {
            HomeId = "123",
            HomeName = "Cozy Mountain Cabin",
            AvailableSlots = new HashSet<DateOnly>
            {
                DateOnly.Parse("2025-10-15"),
                DateOnly.Parse("2025-10-16"),
                DateOnly.Parse("2025-10-17"),
                DateOnly.Parse("2025-11-01"),
                DateOnly.Parse("2025-11-02"),
                DateOnly.Parse("2025-11-03")
            }
        });

        // Home 2 - Available for October 17-19
        Homes.TryAdd("456", new Home
        {
            HomeId = "456",
            HomeName = "Beach House Paradise",
            AvailableSlots = new HashSet<DateOnly>
            {
                DateOnly.Parse("2025-10-17"),
                DateOnly.Parse("2025-10-18"),
                DateOnly.Parse("2025-10-19"),
                DateOnly.Parse("2025-11-10"),
                DateOnly.Parse("2025-11-11")
            }
        });

        // Home 3 - Available for October 15-16 (exact match for test case)
        Homes.TryAdd("789", new Home
        {
            HomeId = "789",
            HomeName = "Urban Loft Downtown",
            AvailableSlots = new HashSet<DateOnly>
            {
                DateOnly.Parse("2025-10-15"),
                DateOnly.Parse("2025-10-16"),
                DateOnly.Parse("2025-10-20"),
                DateOnly.Parse("2025-10-21"),
                DateOnly.Parse("2025-10-22")
            }
        });

        // Home 4 - Available for longer range
        Homes.TryAdd("101", new Home
        {
            HomeId = "101",
            HomeName = "Luxury Villa with Pool",
            AvailableSlots = new HashSet<DateOnly>
            {
                DateOnly.Parse("2025-10-15"),
                DateOnly.Parse("2025-10-16"),
                DateOnly.Parse("2025-10-17"),
                DateOnly.Parse("2025-10-18"),
                DateOnly.Parse("2025-10-19"),
                DateOnly.Parse("2025-10-20"),
                DateOnly.Parse("2025-10-21"),
                DateOnly.Parse("2025-11-05"),
                DateOnly.Parse("2025-11-06"),
                DateOnly.Parse("2025-11-07")
            }
        });

        // Home 5 - Available for different month
        Homes.TryAdd("202", new Home
        {
            HomeId = "202",
            HomeName = "Rustic Farmhouse",
            AvailableSlots = new HashSet<DateOnly>
            {
                DateOnly.Parse("2025-11-15"),
                DateOnly.Parse("2025-11-16"),
                DateOnly.Parse("2025-11-17"),
                DateOnly.Parse("2025-12-01"),
                DateOnly.Parse("2025-12-02")
            }
        });

        Homes.TryAdd("303", new Home
        {
            HomeId = "303",
            HomeName = "Modern Studio Apartment",
            AvailableSlots = new HashSet<DateOnly>
            {
                DateOnly.Parse("2025-10-15"),
                DateOnly.Parse("2025-10-16"),
                DateOnly.Parse("2025-10-17"),
                DateOnly.Parse("2025-10-18"),
                DateOnly.Parse("2025-10-19"),
                DateOnly.Parse("2025-10-20"),
                DateOnly.Parse("2025-10-21"),
                DateOnly.Parse("2025-10-22"),
                DateOnly.Parse("2025-10-23"),
                DateOnly.Parse("2025-10-24"),
                DateOnly.Parse("2025-10-25"),
                DateOnly.Parse("2025-10-26"),
                DateOnly.Parse("2025-10-27"),
                DateOnly.Parse("2025-10-28"),
                DateOnly.Parse("2025-10-29"),
                DateOnly.Parse("2025-10-30")
            }
        });

        Homes.TryAdd("404", new Home
        {
            HomeId = "404",
            HomeName = "Seaside Cottage",
            AvailableSlots = new HashSet<DateOnly>
            {
                DateOnly.Parse("2025-11-20"),
                DateOnly.Parse("2025-11-21"),
                DateOnly.Parse("2025-11-22")
            }
        });

        // Home 8 - Available around current date (September 2025)
        Homes.TryAdd("505", new Home
        {
            HomeId = "505",
            HomeName = "Autumn Retreat",
            AvailableSlots = new HashSet<DateOnly>
            {
                DateOnly.Parse("2025-09-20"),
                DateOnly.Parse("2025-09-21"),
                DateOnly.Parse("2025-09-22"),
                DateOnly.Parse("2025-09-23"),
                DateOnly.Parse("2025-09-24")
            }
        });

        // Home 9 - Available for October 2025
        Homes.TryAdd("606", new Home
        {
            HomeId = "606",
            HomeName = "Winter Cabin",
            AvailableSlots = new HashSet<DateOnly>
            {
                DateOnly.Parse("2025-10-01"),
                DateOnly.Parse("2025-10-02"),
                DateOnly.Parse("2025-10-03"),
                DateOnly.Parse("2025-10-15"),
                DateOnly.Parse("2025-10-16")
            }
        });

        // Home 10 - Available for the full 40-day range (September 21 to October 30)
        Homes.TryAdd("707", new Home
        {
            HomeId = "707",
            HomeName = "Extended Stay Villa",
            AvailableSlots = new HashSet<DateOnly>
            {
                DateOnly.Parse("2025-09-21"),
                DateOnly.Parse("2025-09-22"),
                DateOnly.Parse("2025-09-23"),
                DateOnly.Parse("2025-09-24"),
                DateOnly.Parse("2025-09-25"),
                DateOnly.Parse("2025-09-26"),
                DateOnly.Parse("2025-09-27"),
                DateOnly.Parse("2025-09-28"),
                DateOnly.Parse("2025-09-29"),
                DateOnly.Parse("2025-09-30"),
                DateOnly.Parse("2025-10-01"),
                DateOnly.Parse("2025-10-02"),
                DateOnly.Parse("2025-10-03"),
                DateOnly.Parse("2025-10-04"),
                DateOnly.Parse("2025-10-05"),
                DateOnly.Parse("2025-10-06"),
                DateOnly.Parse("2025-10-07"),
                DateOnly.Parse("2025-10-08"),
                DateOnly.Parse("2025-10-09"),
                DateOnly.Parse("2025-10-10"),
                DateOnly.Parse("2025-10-11"),
                DateOnly.Parse("2025-10-12"),
                DateOnly.Parse("2025-10-13"),
                DateOnly.Parse("2025-10-14"),
                DateOnly.Parse("2025-10-15"),
                DateOnly.Parse("2025-10-16"),
                DateOnly.Parse("2025-10-17"),
                DateOnly.Parse("2025-10-18"),
                DateOnly.Parse("2025-10-19"),
                DateOnly.Parse("2025-10-20"),
                DateOnly.Parse("2025-10-21"),
                DateOnly.Parse("2025-10-22"),
                DateOnly.Parse("2025-10-23"),
                DateOnly.Parse("2025-10-24"),
                DateOnly.Parse("2025-10-25"),
                DateOnly.Parse("2025-10-26"),
                DateOnly.Parse("2025-10-27"),
                DateOnly.Parse("2025-10-28"),
                DateOnly.Parse("2025-10-29"),
                DateOnly.Parse("2025-10-30")
            }
        });
    }
}

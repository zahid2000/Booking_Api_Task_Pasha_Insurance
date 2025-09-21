# Booking API

A high-performance .NET Core Web API that allows users to retrieve a list of available homes for a given date range. The system is optimized for memory usage and performance, handling large datasets efficiently with in-memory storage.

## Features

- **Date Range Filtering**: Find homes available for specific date ranges
- **High Performance**: Optimized for large datasets with parallel processing and caching
- **Memory Efficient**: In-memory storage with intelligent caching mechanisms
- **Comprehensive Testing**: Full integration test coverage
- **Health Monitoring**: Built-in health checks and metrics
- **Clean Architecture**: SOLID principles with layered architecture
- **Async Operations**: Non-blocking API calls with cancellation support

## Architecture

### Project Structure

```
Booking.API/
├── Controllers/           # API Controllers
│   └── HomesController.cs
├── Services/             # Business Logic Layer
│   ├── Interfaces/
│   │   └── IHomeService.cs
│   └── HomeService.cs
├── Data/                 # Data Access Layer
│   └── InMemoryData.cs
├── Entities/             # Domain Models
│   ├── Home.cs
├── Dtos/
│    ├── ErrorResponse.cs
│    └── Home/
│    ├── HomeDto.cs
│    └── AvailableHomeResponse.cs
└── Program.cs           # Application Entry Point

Booking.Api.Test/
└── HomesControllerTest.cs  # Integration Tests
```

### Architecture Principles

1. **Clean Architecture**: Separation of concerns with distinct layers
2. **SOLID Principles**: Single responsibility, dependency inversion
3. **Repository Pattern**: In-memory data access abstraction
4. **Service Layer**: Business logic encapsulation
5. **DTO Pattern**: Data transfer objects for API responses

### Filtering Logic

The core filtering algorithm works as follows:

1. **Date Range Generation**: Creates a HashSet of all dates in the requested range
2. **Subset Matching**: Uses `HashSet.IsSubsetOf()` for O(n) complexity filtering
3. **Parallel Processing**: Leverages PLINQ for concurrent home evaluation
4. **Caching**: Date ranges are cached to avoid regeneration
5. **Early Exit**: Returns immediately if no homes exist

```csharp
// Core filtering logic
var dateRange = GetOrCreateDateRange(startDate, endDate);
var availableHomes = InMemoryHomeData.Homes.Values
    .AsParallel()
    .Where(home => dateRange.IsSubsetOf(home.AvailableSlots))
    .Select(home => CreateHomeDto(home, dateRange))
    .ToList();
```

## API Endpoints

### GET /api/available-homes

Retrieves homes available for a specific date range.

**Query Parameters:**
- `startDate` (required): Start date in YYYY-MM-DD format
- `endDate` (required): End date in YYYY-MM-DD format

**Response Format:**
```json
{
  "status": "OK",
  "homes": [
    {
      "homeId": "123",
      "homeName": "Cozy Mountain Cabin",
      "availableSlots": [
        "2025-10-15",
        "2025-10-16"
      ]
    }
  ]
}
```

**Error Responses:**
- `400 Bad Request`: Invalid date format, missing parameters, or invalid range
- `408 Request Timeout`: Request was cancelled
- `500 Internal Server Error`: Unexpected server error

### GET /health

Health check endpoint for monitoring system status.

**Response:**
```json
{
  "status": "Healthy",
  "checks": [
    {
      "name": "memory",
      "status": "Healthy",
      "description": "Memory usage: 45MB",
      "duration": 0.1234
    },
    {
      "name": "homes_data",
      "status": "Healthy", 
      "description": "Homes loaded: 7",
      "duration": 0.0567
    }
  ],
  "totalDuration": 0.1801
}
```

### GET /metrics

System metrics endpoint for performance monitoring.

**Response:**
```json
{
  "homes": { "total": 7 },
  "cache": { "size": 3 },
  "memory": { "usageMB": 45 },
  "timestamp": "2025-01-27T10:30:00.000Z"
}
```

## How to Run the Application

### Prerequisites

- .NET 8.0 SDK or later
- Visual Studio 2022, VS Code, or any .NET-compatible IDE

### Running the API

1. **Clone the repository:**
   ```bash
   git clone <repository-url>
   cd Booking.API
   ```

2. **Restore dependencies:**
   ```bash
   dotnet restore
   ```

3. **Run the application:**
   ```bash
   dotnet run --project Booking.API
   ```

4. **Access the API:**
   - API Base URL: `https://localhost:7027` (HTTPS) or `http://localhost:5001` (HTTP)
   - Swagger UI: `https://localhost:7027` (automatically redirects to Swagger in development)
   - Health Check: `https://localhost:7027/health`
   - Metrics: `https://localhost:7027/metrics`

### Running Tests

```bash
# Run all tests
dotnet test

# Run tests with detailed output
dotnet test --logger "console;verbosity=detailed"

# Run tests for specific project
dotnet test Booking.Api.Test
```

## How to Test the Application

### Manual Testing with Swagger UI

1. Navigate to `https://localhost:7027` in your browser
2. Use the Swagger UI to test the `/api/available-homes` endpoint
3. Try different date ranges and observe the responses

### Example API Calls

```bash
# Get homes available for July 15-16, 2025
curl "https://localhost:7027/api/available-homes?startDate=2025-10-15&endDate=2025-10-16"

# Get homes available for a single day
curl "https://localhost:7027/api/available-homes?startDate=2025-10-15&endDate=2025-10-15"

# Test error handling - invalid date format
curl "https://localhost:7027/api/available-homes?startDate=invalid&endDate=2025-10-16"

# Test error handling - missing parameters
curl "https://localhost:7027/api/available-homes"
```

### Automated Testing

The project includes comprehensive integration tests covering:

- ✅ Valid date range requests
- ✅ Empty result scenarios
- ✅ Invalid date format handling
- ✅ Invalid date range validation
- ✅ Large date range limits
- ✅ Missing parameter validation
- ✅ Concurrent request handling
- ✅ JSON response validation
- ✅ Available slots accuracy

Run tests to verify all scenarios:
```bash
dotnet test --logger "console;verbosity=normal"
```

## Performance Optimizations

### Memory Management
- **ConcurrentDictionary**: Thread-safe in-memory storage
- **HashSet Operations**: O(1) lookup and O(n) subset operations
- **Date Range Caching**: Avoids regeneration of common date ranges
- **Memory Monitoring**: Health checks track memory usage

### Processing Optimizations
- **Parallel Processing**: PLINQ with configurable degree of parallelism
- **Early Exit**: Immediate return for empty datasets
- **Cancellation Support**: Proper handling of request cancellation
- **Consistent Ordering**: Predictable results for better caching

### Caching Strategy
- **Date Range Cache**: Frequently requested date ranges are cached
- **Cache Key Format**: `{startDate}_{endDate}` for efficient lookup
- **Memory Bounds**: Cache size monitoring and management

## Data Model

### Home Entity
```csharp
public class Home
{
    public string HomeId { get; set; }
    public string HomeName { get; set; }
    public HashSet<DateOnly> AvailableSlots { get; set; }
}
```

### Sample Data
The application includes 7 sample homes with diverse availability patterns:
- **Cozy Mountain Cabin**: July 15-17, August 1-3
- **Beach House Paradise**: July 17-19, August 10-11
- **Urban Loft Downtown**: July 15-16, July 20-22
- **Luxury Villa with Pool**: July 15-21, August 5-7
- **Rustic Farmhouse**: August 15-17, September 1-2
- **Modern Studio Apartment**: July 15, 25, 30
- **Seaside Cottage**: August 20-22

## Error Handling

The API provides comprehensive error handling with detailed error messages:

- **Validation Errors**: Clear messages for invalid inputs
- **Business Logic Errors**: Meaningful error descriptions
- **System Errors**: Graceful handling of unexpected issues
- **Cancellation**: Proper timeout and cancellation handling

## Monitoring and Observability

### Logging
- **Request/Response Logging**: All API calls are logged with timing
- **Structured Logging**: JSON-formatted logs with correlation IDs
- **Performance Metrics**: Request duration and throughput tracking

### Health Checks
- **Memory Usage**: Monitors memory consumption
- **Data Availability**: Ensures homes data is loaded
- **System Health**: Overall application health status

### Metrics
- **Request Counter**: Total API requests by method and path
- **Request Duration**: Histogram of request processing times
- **System Metrics**: Memory usage, cache size, data counts

## Development Guidelines

### Code Quality
- **SOLID Principles**: Single responsibility, dependency inversion
- **Clean Code**: Readable, maintainable, and well-documented
- **Async/Await**: Proper asynchronous programming patterns
- **Error Handling**: Comprehensive exception handling

### Testing Strategy
- **Integration Tests**: Real API endpoint testing
- **Edge Cases**: Boundary condition testing
- **Performance Tests**: Concurrent request handling
- **Error Scenarios**: Invalid input and error response validation

## Future Enhancements

Potential improvements for production deployment:

1. **Database Integration**: Replace in-memory storage with persistent database
2. **Authentication/Authorization**: Add security layers
3. **Rate Limiting**: Implement request throttling
4. **Caching Layer**: Redis or distributed caching
5. **Load Balancing**: Horizontal scaling support
6. **API Versioning**: Version management for API evolution
7. **OpenAPI Documentation**: Enhanced API documentation
8. **Docker Support**: Containerization for deployment

## License

This project is created for technical assessment purposes.

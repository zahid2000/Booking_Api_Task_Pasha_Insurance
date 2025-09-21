using Booking.API.Dtos;
using Booking.API.Dtos.Home;
using Booking.API.Services.Interfaces;
using Booking.API.Validators;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace Booking.API.Controllers
{
    [Route("api/available-homes")]
    [ApiController]
    public class HomesController : ControllerBase
    {
        private readonly IHomeService _homeService;
        private readonly ILogger<HomesController> _logger;
        private readonly IValidator<GetAvailableHomesRequest> _validator;

        public HomesController(
            IHomeService homeService,
            ILogger<HomesController> logger,
            IValidator<GetAvailableHomesRequest> validator)
        {
            _homeService = homeService;
            _logger = logger;
            _validator = validator;
        }

        [HttpGet]
        [ProducesResponseType(typeof(AvailableHomeResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Get([FromQuery] string? startDate, [FromQuery] string? endDate, CancellationToken ct)
        {
            try
            {
                var request = new GetAvailableHomesRequest
                {
                    StartDate = startDate ?? string.Empty,
                    EndDate = endDate ?? string.Empty
                };

                var validationResult = await _validator.ValidateAsync(request, ct);
                if (!validationResult.IsValid)
                {
                    var firstError = validationResult.Errors.First();
                    return BadRequest(new ErrorResponse
                    {
                        Error = "Validation failed",
                        Details = firstError.ErrorMessage
                    });
                }

                _logger.LogInformation("Processing request for date range: {StartDate} to {EndDate}", request.StartDate, request.EndDate);

                var homes = await _homeService.GetAvailableHomesAsync(request, ct);

                _logger.LogInformation("Successfully returned {Count} available homes", homes.Count);

                return Ok(new AvailableHomeResponse { Homes = homes });
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("Request was cancelled for date range: {StartDate} to {EndDate}", startDate, endDate);
                return StatusCode(StatusCodes.Status408RequestTimeout, new ErrorResponse
                {
                    Error = "Request timeout",
                    Details = "The request was cancelled or timed out"
                });
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning("Invalid argument: {Message}", ex.Message);
                return BadRequest(new ErrorResponse
                {
                    Error = "Invalid argument",
                    Details = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred while processing request for date range: {StartDate} to {EndDate}", startDate, endDate);
                return StatusCode(StatusCodes.Status500InternalServerError, new ErrorResponse
                {
                    Error = "Internal server error",
                    Details = "An unexpected error occurred while processing your request"
                });
            }
        }
    }
}

using Booking.API.Dtos.Home;
using FluentValidation;

namespace Booking.API.Validators;

public class GetAvailableHomesRequestValidator : AbstractValidator<GetAvailableHomesRequest>
{
    public GetAvailableHomesRequestValidator()
    {
        RuleFor(x => x.StartDate)
            .NotEmpty()
            .WithMessage("Start date is required")
            .Must(BeValidDate)
            .WithMessage("Start date must be in valid format (yyyy-MM-dd)")
            .Must(BeFutureDate)
            .WithMessage("Start date cannot be in the past");

        RuleFor(x => x.EndDate)
            .NotEmpty()
            .WithMessage("End date is required")
            .Must(BeValidDate)
            .WithMessage("End date must be in valid format (yyyy-MM-dd)")
            .Must(BeFutureDate)
            .WithMessage("End date cannot be in the past");

        RuleFor(x => x)
            .Must(HaveValidDateRange)
            .WithMessage("Start date must be earlier than or equal to end date")
            .Must(HaveReasonableRange)
            .WithMessage("Date range cannot exceed 90 days");
    }

    private static bool BeValidDate(string dateString)
    {
        return DateOnly.TryParse(dateString, out _);
    }

    private static bool BeFutureDate(string dateString)
    {
        if (!DateOnly.TryParse(dateString, out var date))
            return false;

        var today = DateOnly.FromDateTime(DateTime.Today);
        return date >= today;
    }

    private static bool HaveValidDateRange(GetAvailableHomesRequest request)
    {
        if (!DateOnly.TryParse(request.StartDate, out var startDate) ||
            !DateOnly.TryParse(request.EndDate, out var endDate))
            return false;

        return startDate <= endDate;
    }

    private static bool HaveReasonableRange(GetAvailableHomesRequest request)
    {
        if (!DateOnly.TryParse(request.StartDate, out var startDate) ||
            !DateOnly.TryParse(request.EndDate, out var endDate))
            return false;

        var daysDifference = endDate.DayNumber - startDate.DayNumber;
        return daysDifference <= 90;
    }
}

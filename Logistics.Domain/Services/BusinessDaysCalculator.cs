using Logistics.Domain.Interfaces.Services;

namespace Logistics.Domain.Services;

public sealed class BusinessDaysCalculator : IBusinessDaysCalculator
{
    private static readonly HashSet<DateOnly> Holidays = new()
    {
        new DateOnly(2026,1,1),
        new DateOnly(2026,1,26),
        new DateOnly(2026,3,30),
        new DateOnly(2026,5,1),
        new DateOnly(2026,6,1),
        new DateOnly(2026,6,29),
        new DateOnly(2026,7,20),
        new DateOnly(2026,8,17),
        new DateOnly(2026,10,20),
        new DateOnly(2026,11,9),
        new DateOnly(2026,12,8)
    };

    public DateTime AddBusinessDays(DateTime startDate, int businessDays)
    {
        if (businessDays == 0)
        {
            return startDate.Date;
        }

        var date = startDate.Date;
        var remaining = businessDays;
        while (remaining > 0)
        {
            date = date.AddDays(1);
            if (IsBusinessDay(date))
            {
                remaining--;
            }
        }

        return date;
    }

    public int CountBusinessDays(DateTime startDate, DateTime endDate)
    {
        var from = startDate.Date;
        var to = endDate.Date;
        if (to < from)
        {
            return 0;
        }

        var days = 0;
        for (var d = from; d <= to; d = d.AddDays(1))
        {
            if (IsBusinessDay(d))
            {
                days++;
            }
        }

        return days;
    }

    private static bool IsBusinessDay(DateTime date)
    {
        if (date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
        {
            return false;
        }

        return !Holidays.Contains(DateOnly.FromDateTime(date));
    }
}

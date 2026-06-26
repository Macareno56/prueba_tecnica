namespace Logistics.Domain.Interfaces.Services;

public interface IBusinessDaysCalculator
{
    DateTime AddBusinessDays(DateTime startDate, int businessDays);
    int CountBusinessDays(DateTime startDate, DateTime endDate);
}

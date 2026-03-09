using ShiftTracker.Domain.Entities;

namespace ShiftTracker.Application.Interfaces;

public interface IShiftRepository
{
    Task<Shift> GetActiveShiftAsync();

    Task SaveOrUpdateAsync(Shift shift);

    Task<List<Shift>> GetHistoryAsync();
}
using ShiftTracker.Application.Interfaces;
using ShiftTracker.Domain.Entities;

namespace ShiftTracker.Infrastructure.Persistence;

public class ShiftRepository : IShiftRepository
{
    private static readonly List<Shift> _shifts = new();

    //GetActiveShift
    public async Task<Shift> GetActiveShiftAsync()
    {
        var activeShift = _shifts.LastOrDefault() ?? new Shift();
        return await Task.FromResult(activeShift);
    }

    //Save or Update Shift
    public async Task SaveOrUpdateAsync(Shift shift)
    {
        if (!_shifts.Any(s => s.ID == shift.ID))
        {
            shift.ID = _shifts.Count + 1;
            _shifts.Add(shift);
        }

        await Task.CompletedTask;
    }
    //Get History of Shifts
    public async Task<List<Shift>> GetHistoryAsync()
    {
        return await Task.FromResult(_shifts.ToList());
    }
}
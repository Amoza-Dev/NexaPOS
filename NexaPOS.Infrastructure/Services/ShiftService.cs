using Microsoft.EntityFrameworkCore;
using NexaPOS.Application.DTOs.Shifts;
using NexaPOS.Application.Interfaces;
using NexaPOS.Domain.Entities;
using NexaPOS.Infrastructure.Persistence;

namespace NexaPOS.Infrastructure.Services;

public class ShiftService : IShiftService
{
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

    public ShiftService(IDbContextFactory<ApplicationDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<(List<ShiftsDto> Items, int TotalCount)> GetAllShiftsAsync(
        Guid? branchId = null,
        string? searchTerm = null,
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        var query = context.Shifts
            .AsNoTracking()
            .Include(s => s.Branch)
            .Where(s => !s.IsDeleted)
            .AsQueryable();

        // فلتەرکردن بەپێی لق
        if (branchId.HasValue)
        {
            query = query.Where(s => s.BranchId == branchId.Value);
        }

        // گەڕان بەدوای ناو یان بەڕێوەبەردا
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            query = query.Where(s => s.Name.Contains(term) || (s.ManagerName != null && s.ManagerName.Contains(term)));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(s => s.Name)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(s => new ShiftsDto
            {
                Id = s.Id,
                Name = s.Name,
                StartTime = s.StartTime,
                EndTime = s.EndTime,
                ManagerName = s.ManagerName,
                BranchId = s.BranchId,
                BranchName = s.Branch != null ? s.Branch.Name : null
            })
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<ShiftsDto?> GetShiftByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        var shift = await context.Shifts
            .AsNoTracking()
            .Include(s => s.Branch)
            .FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted, cancellationToken);

        if (shift is null)
            return null;

        return new ShiftsDto
        {
            Id = shift.Id,
            Name = shift.Name,
            StartTime = shift.StartTime,
            EndTime = shift.EndTime,
            ManagerName = shift.ManagerName,
            BranchId = shift.BranchId,
            BranchName = shift.Branch?.Name
        };
    }

    public async Task<Guid> CreateShiftAsync(
        CreateShiftDto request,
        CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        // پشکنینی بوونی لق
        var branchExists = await context.Branches
            .AnyAsync(b => b.Id == request.BranchId && !b.IsDeleted, cancellationToken);

        if (!branchExists)
        {
            throw new InvalidOperationException("لقەکە نەدۆزرایەوە.");
        }

        // پشکنینی دووبارە نەبوونی ناوی شەفت لە هەمان لقدا
        var nameExists = await context.Shifts
            .AnyAsync(s => s.BranchId == request.BranchId && s.Name == request.Name.Trim() && !s.IsDeleted, cancellationToken);

        if (nameExists)
        {
            throw new InvalidOperationException("ناوی ئەم شەفتە پێشتر لەم لقەدا تۆمار کراوە.");
        }

        var shift = new Shift
        {
            Id = request.Id == Guid.Empty ? Guid.NewGuid() : request.Id,
            Name = request.Name.Trim(),
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            ManagerName = request.ManagerName?.Trim(),
            BranchId = request.BranchId
        };

        context.Shifts.Add(shift);
        await context.SaveChangesAsync(cancellationToken);

        return shift.Id;
    }

    public async Task UpdateShiftAsync(
        Guid id,
        UpdateShiftDto request,
        CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        var shift = await context.Shifts
            .FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted, cancellationToken);

        if (shift is null)
        {
            throw new KeyNotFoundException("شەفتەکە نەدۆزرایەوە.");
        }

        // پشکنینی ناو بۆ هەمان لق (جگە لە خۆی)
        var nameExists = await context.Shifts
            .AnyAsync(s => s.BranchId == request.BranchId && s.Name == request.Name.Trim() && s.Id != id && !s.IsDeleted, cancellationToken);

        if (nameExists)
        {
            throw new InvalidOperationException("ناوی ئەم شەفتە پێشتر لەم لقەدا تۆمار کراوە.");
        }

        shift.Name = request.Name.Trim();
        shift.StartTime = request.StartTime;
        shift.EndTime = request.EndTime;
        shift.ManagerName = request.ManagerName?.Trim();
        shift.BranchId = request.BranchId;

        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteShiftAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();

        var shift = await context.Shifts
            .FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted, cancellationToken);

        if (shift is null)
        {
            throw new KeyNotFoundException("شەفتەکە نەدۆزرایەوە.");
        }

        context.Shifts.Remove(shift);
        await context.SaveChangesAsync(cancellationToken);
    }
}
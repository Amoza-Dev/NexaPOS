
using Microsoft.EntityFrameworkCore;
using NexaPOS.Application.DTOs.Unit;
using NexaPOS.Application.Interfaces;
using NexaPOS.Domain.Entities;

namespace NexaPOS.Infrastructure.Services;

public class UnitService : IUnitService
{
    private readonly IApplicationDbContext _context;

    public UnitService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> CreateUnitAsync(
        CreateUnitDto request,
        CancellationToken cancellationToken = default)
    {
        var name = request.Name?.Trim();
        var symbol = request.Symbol?.Trim();

        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidOperationException("ناوی یەکە پێویستە.");

        if (string.IsNullOrWhiteSpace(symbol))
            throw new InvalidOperationException("هێمای یەکە پێویستە.");

        if (await ExistsByNameAsync(name, cancellationToken))
            throw new InvalidOperationException(
                "ئەم ناوی یەکەیە پێشتر تۆمارکراوە.");

        var unit = new Unit
        {
            Id = Guid.NewGuid(),
            Name = name,
            Symbol = symbol,
            IsActive = request.IsActive,
            IsDeleted = false
        };

        _context.Units.Add(unit);

        await _context.SaveChangesAsync(cancellationToken);

        return unit.Id;
    }

    public async Task UpdateUnitAsync(
        Guid id,
        UpdateUnitDto request,
        CancellationToken cancellationToken = default)
    {
        var unit = await _context.Units
            .FirstOrDefaultAsync(
                u => u.Id == id && !u.IsDeleted,
                cancellationToken);

        if (unit == null)
            throw new KeyNotFoundException("یەکە نەدۆزراوەتەوە.");

        var name = request.Name?.Trim();
        var symbol = request.Symbol?.Trim();

        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidOperationException("ناوی یەکە پێویستە.");

        if (string.IsNullOrWhiteSpace(symbol))
            throw new InvalidOperationException("هێمای یەکە پێویستە.");

        var duplicateName = await _context.Units
            .AnyAsync(
                u => !u.IsDeleted
                     && u.Id != id
                     && u.Name.ToLower() == name.ToLower(),
                cancellationToken);

        if (duplicateName)
            throw new InvalidOperationException(
                "ئەم ناوی یەکەیە پێشتر بۆ یەکەیەکی تر تۆمارکراوە.");

        unit.Name = name;
        unit.Symbol = symbol;
        unit.IsActive = request.IsActive;

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteUnitAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var unit = await _context.Units
            .FirstOrDefaultAsync(
                u => u.Id == id && !u.IsDeleted,
                cancellationToken);

        if (unit == null)
            throw new KeyNotFoundException("یەکە نەدۆزراوەتەوە.");

        var isUsed = await _context.ProductUnits
            .AnyAsync(
                p => p.UnitId == id && !p.IsDeleted,
                cancellationToken);

        if (isUsed)
            throw new InvalidOperationException(
                "ناتوانیت ئەم یەکەیە بسڕیتەوە چونکە بە بەرهەمێکەوە بەستراوەتەوە.");

        _context.Units.Remove(unit);

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<UnitDto>> GetAllUnitsAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Units
            .Where(u => !u.IsDeleted)
            .OrderBy(u => u.Name)
            .Select(u => new UnitDto
            {
                Id = u.Id,
                Name = u.Name,
                Symbol = u.Symbol,
                IsActive = u.IsActive
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsByNameAsync(
        string name,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(name))
            return false;

        var normalizedName = name.Trim().ToLower();

        return await _context.Units
            .AnyAsync(
                u => !u.IsDeleted
                     && u.Name.ToLower() == normalizedName,
                cancellationToken);
    }
}

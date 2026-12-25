
using Microsoft.EntityFrameworkCore;
using NexaPOS.Application.DTOs.ExpenseType;
using NexaPOS.Application.Interfaces;
using NexaPOS.Domain.Entities;

namespace NexaPOS.Infrastructure.Services;

public class ExpenseTypeService : IExpenseTypeService
{
    private readonly IApplicationDbContext _context;

    public ExpenseTypeService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> CreateExpenseTypeAsync(
        CreateExpenseTypeDto request,
        CancellationToken cancellationToken = default)
    {
        var name = request.Name?.Trim();
        var description = request.Description?.Trim();

        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidOperationException(
                "ناوی جۆری خەرجی پێویستە.");

        if (await ExistsByNameAsync(name, cancellationToken))
            throw new InvalidOperationException(
                "ئەم ناوی جۆری خەرجییە پێشتر تۆمارکراوە.");

        var expenseType = new ExpenseType
        {
            Id = Guid.NewGuid(),
            Name = name,
            Description = string.IsNullOrWhiteSpace(description)
                ? null
                : description,
            IsActive = true,
            IsDeleted = false
        };

        _context.ExpenseTypes.Add(expenseType);

        await _context.SaveChangesAsync(cancellationToken);

        return expenseType.Id;
    }

    public async Task UpdateExpenseTypeAsync(
        Guid id,
        UpdateExpenseTypeDto request,
        CancellationToken cancellationToken = default)
    {
        var expenseType = await _context.ExpenseTypes
            .FirstOrDefaultAsync(
                x => x.Id == id && !x.IsDeleted,
                cancellationToken);

        if (expenseType == null)
            throw new KeyNotFoundException(
                "جۆری خەرجی نەدۆزراوەتەوە.");

        var name = request.Name?.Trim();
        var description = request.Description?.Trim();

        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidOperationException(
                "ناوی جۆری خەرجی پێویستە.");

        var duplicateName = await _context.ExpenseTypes
            .AnyAsync(
                x => !x.IsDeleted
                     && x.Id != id
                     && x.Name.ToLower() == name.ToLower(),
                cancellationToken);

        if (duplicateName)
            throw new InvalidOperationException(
                "ئەم ناوی جۆری خەرجییە پێشتر بۆ جۆرێکی تر تۆمارکراوە.");

        expenseType.Name = name;
        expenseType.Description = string.IsNullOrWhiteSpace(description)
            ? null
            : description;
        expenseType.IsActive = request.IsActive;

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteExpenseTypeAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var expenseType = await _context.ExpenseTypes
            .FirstOrDefaultAsync(
                x => x.Id == id && !x.IsDeleted,
                cancellationToken);

        if (expenseType == null)
            throw new KeyNotFoundException(
                "جۆری خەرجی نەدۆزراوەتەوە.");

        _context.ExpenseTypes.Remove(expenseType);

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<ExpenseTypeDto>> GetAllExpenseTypesAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.ExpenseTypes
            .Where(x => !x.IsDeleted)
            .OrderBy(x => x.Name)
            .Select(x => new ExpenseTypeDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                IsActive = x.IsActive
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

        return await _context.ExpenseTypes
            .AnyAsync(
                x => !x.IsDeleted
                     && x.Name.ToLower() == normalizedName,
                cancellationToken);
    }
}

using Microsoft.EntityFrameworkCore;
using NexaPOS.Application.DTOs.Unit;
using NexaPOS.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace NexaPOS.Infrastructure.Services
{
    public class UnitService : IUnitService
    {
        private readonly IApplicationDbContext _context;

        public UnitService(IApplicationDbContext context)
        {
            _context = context;
        }

        // =========================
        // CREATE
        // =========================

        public async Task<Guid> CreateUnitAsync(
            CreateUnitDto request,
            CancellationToken cancellationToken = default)
        {
            // پشکنینی دووبارە نەبوونەوەی ناو
            if (await ExistsByNameAsync(
                request.Name,
                cancellationToken))
            {
                throw new InvalidOperationException(
                    "ئەم ناوی یەکەیە پێشتر تۆمارکراوە.");
            }

            var unit = new Domain.Entities.Unit
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Symbol = request.Symbol,
                IsActive = true,
                IsDeleted = false
            };

            _context.Units.Add(unit);

            await _context.SaveChangesAsync(
                cancellationToken);

            return unit.Id;
        }

        // =========================
        // DELETE
        // =========================

        public async Task DeleteUnitAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var unit = await _context.Units.FindAsync(
                new object[] { id },
                cancellationToken);

            if (unit == null)
            {
                throw new KeyNotFoundException(
                    "یەکە نەدۆزراوەتەوە");
            }

            // پشکنین دەکەین ئەگەر Unit بە Product ـێک
            // بەستراوەتەوە
            var isUsed = await _context.ProductUnits
                .AnyAsync(
                    p =>
                        p.UnitId == id &&
                        !p.IsDeleted,
                    cancellationToken);

            if (isUsed)
            {
                throw new InvalidOperationException(
                    "ناتوانیت ئەم یەکەیە بسڕیتەوە چونکە بەستراوە بە یەکێک لە بەرهەمەکانەوە.");
            }

            // Soft Delete لەلایەن ApplicationDbContext ـەوە
            // جێبەجێ دەکرێت
            _context.Units.Remove(unit);

            await _context.SaveChangesAsync(
                cancellationToken);
        }

        // =========================
        // GET ALL
        // =========================

        public async Task<List<UnitDto>> GetAllUnitsAsync(
            CancellationToken cancellationToken = default)
        {
            return await _context.Units
                .Where(u => !u.IsDeleted)
                .Select(u => new UnitDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    Symbol = u.Symbol,
                    IsActive = u.IsActive
                })
                .ToListAsync(cancellationToken);
        }

        // =========================
        // UPDATE
        // =========================

        public async Task UpdateUnitAsync(
            Guid id,
            UpdateUnitDto dto,
            CancellationToken cancellationToken = default)
        {
            var unit = await _context.Units.FindAsync(
                new object[] { id },
                cancellationToken);

            if (unit == null)
            {
                throw new KeyNotFoundException(
                    "یەکە نەدۆزراوەتەوە");
            }

            // پشکنینی ناوی دووبارە
            if (
                !string.Equals(
                    unit.Name,
                    dto.Name,
                    StringComparison.OrdinalIgnoreCase)
                &&
                await ExistsByNameAsync(
                    dto.Name,
                    cancellationToken))
            {
                throw new InvalidOperationException(
                    "ئەم ناوی یەکەیە پێشتر بۆ یەکەیەکی تر تۆمارکراوە.");
            }

            unit.Name = dto.Name;
            unit.Symbol = dto.Symbol;
            unit.IsActive = dto.IsActive;

            await _context.SaveChangesAsync(
                cancellationToken);
        }

        // =========================
        // EXISTS BY NAME
        // =========================

        public async Task<bool> ExistsByNameAsync(
            string name,
            CancellationToken cancellationToken = default)
        {
            return await _context.Units
                .AnyAsync(
                    u =>
                        !u.IsDeleted &&
                        u.Name.ToLower() == name.ToLower(),
                    cancellationToken);
        }
    }
}
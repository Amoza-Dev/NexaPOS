
using NexaPOS.Application.DTOs.ExchangeRate;

namespace NexaPOS.Application.Interfaces;

public interface IExchangeRateService
{
    Task<IEnumerable<ExchangeRateDto>> GetAllAsync();

    Task<ExchangeRateDto?> GetByIdAsync(Guid id);

    Task<ExchangeRateDto> CreateAsync(CreateExchangeRateDto dto);

    Task UpdateAsync(UpdateExchangeRateDto dto);

    Task DeleteAsync(Guid id);
}

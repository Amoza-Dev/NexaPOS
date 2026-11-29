using NexaPOS.Application.DTOs.Currency;
using System;
using System.Collections.Generic;
using System.Text;

namespace NexaPOS.Application.Interfaces
{
    public interface ICurrencyService
    {
        Task<IEnumerable<CurrencyDto>> GetAllAsync();
        Task SetBaseCurrencyAsync(Guid id);
        Task<CurrencyDto?> GetByIdAsync(Guid id);
        Task<CurrencyDto> CreateAsync(CreateCurrencyDto dto);
        Task UpdateAsync(UpdateCurrencyDto dto);
        Task DeleteAsync(Guid id);
    }
}

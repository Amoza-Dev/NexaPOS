using NexaPOS.Application.DTOs;
using NexaPOS.Application.DTOs.ExchangeRate;

namespace NexaPOS.Application.Interfaces
{
    public interface IExchangeRateHistoryService
    {
        // هێنانی هەموو مێژووی نرخەکان
        Task<List<ExchangeRateHistoryDto>> GetAllAsync();

        // هێنانی مێژووی نرخەکان بۆ نرخێکی دیاریکراو
        Task<List<ExchangeRateHistoryDto>> GetByExchangeRateIdAsync(Guid exchangeRateId);

        // تۆمارکردنی گۆڕانکاری نوێ لە نرخدا
        Task AddAsync(CreateExchangeRateHistoryDto dto);
    }
}
using BikeDealerWebAPI.Data;
using BikeDealerWebAPI.Models;
using BikeDealerWebAPI.Services.Dtos;
using BikeDealerWebAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory; // 1. Import the caching library
using Microsoft.ML;
using Microsoft.ML.Transforms.TimeSeries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BikeDealerWebAPI.Services
{
    public class ForecastingService : IForecastingService
    {
        private readonly BikeDealerContext _context;
        private readonly MLContext _mlContext;
        private readonly IMemoryCache _cache; // 2. Add a private field for the cache

        // 3. Inject IMemoryCache into the constructor
        public ForecastingService(BikeDealerContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
            _mlContext = new MLContext(seed: 0);
        }

        public async Task<ForecastResultDto> GetForecastForBikeAsync(int bikeId)
        {
            var bike = await _context.BikeStores.FindAsync(bikeId);
            if (bike == null) return null;

            // 4. Create a unique cache key for this bike's prediction engine
            var cacheKey = $"ForecastEngine_{bikeId}";

            // 5. Try to get the prediction engine from the cache
            if (!_cache.TryGetValue(cacheKey, out TimeSeriesPredictionEngine<BikeOrderData, BikeOrderForecast> forecastingEngine))
            {
                // --- If NOT in cache, we do the expensive work ---

                // A. Get historical data
                var historicalData = await GetHistoricalDataForBike(bikeId);

                if (historicalData.Count < 4)
                {
                    // Not enough data, return but don't cache anything
                    return new ForecastResultDto
                    {
                        CurrentStock = bike.AvailableStock,
                        ForecastedDemand = new List<float>(),
                        Suggestion = "Not enough historical order data to generate a reliable forecast."
                    };
                }

                // B. Train the model
                IDataView dataView = _mlContext.Data.LoadFromEnumerable(historicalData);
                var pipeline = _mlContext.Forecasting.ForecastBySsa(
                    outputColumnName: nameof(BikeOrderForecast.ForecastedQuantity),
                    inputColumnName: nameof(BikeOrderData.Quantity),
                    windowSize: 4,
                    seriesLength: historicalData.Count,
                    trainSize: historicalData.Count,
                    horizon: 3
                );
                var model = pipeline.Fit(dataView);

                // C. Create the prediction engine
                forecastingEngine = model.CreateTimeSeriesEngine<BikeOrderData, BikeOrderForecast>(_mlContext);

                // D. Save the new engine to the cache with an expiration time
                var cacheEntryOptions = new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromHours(1)); // Cache for 1 hour

                _cache.Set(cacheKey, forecastingEngine, cacheEntryOptions);
            }

            // --- At this point, we have a forecastingEngine, either new or from the cache ---

            // 6. Use the engine to make a prediction (this part is very fast)
            var forecast = forecastingEngine.Predict();
            var suggestion = GenerateSuggestion(forecast.ForecastedQuantity.ToList(), bike.AvailableStock);

            return new ForecastResultDto
            {
                CurrentStock = bike.AvailableStock,
                ForecastedDemand = forecast.ForecastedQuantity.Select(f => f < 0 ? 0 : (float)Math.Round(f, 1)).ToList(),
                Suggestion = suggestion
            };
        }

        // Helper method to keep the main method clean
        private async Task<List<BikeOrderData>> GetHistoricalDataForBike(int bikeId)
        {
            return await _context.DealerOrders
                .Where(order => order.Status == DealerOrderStatus.Approved && order.BikeId == bikeId)
                .GroupBy(order => new { order.RequestedAt.Year, order.RequestedAt.Month })
                .Select(group => new BikeOrderData
                {
                    Year = group.Key.Year,
                    Month = group.Key.Month,
                    Quantity = group.Sum(order => order.Quantity)
                })
                .OrderBy(d => d.Year).ThenBy(d => d.Month)
                .ToListAsync();
        }

        // The GenerateSuggestion method remains unchanged
        private string GenerateSuggestion(List<float> forecastedDemand, int currentStock)
        {
            var totalForecastedDemand = forecastedDemand.Sum();

            if (totalForecastedDemand <= 0)
            {
                return "No immediate demand forecasted based on historical data.";
            }

            if (totalForecastedDemand > currentStock)
            {
                return $"Warning: Forecasted demand of ~{totalForecastedDemand:F0} units exceeds current stock of {currentStock}. Recommend restocking soon to avoid potential stock-outs.";
            }

            if ((totalForecastedDemand / currentStock) > 0.75)
            {
                return $"High demand expected. Current stock of {currentStock} may be insufficient if demand exceeds the forecast. Monitor closely.";
            }

            return $"Demand appears stable. Current stock of {currentStock} is sufficient for the forecasted demand of ~{totalForecastedDemand:F0} units.";
        }
    }
}
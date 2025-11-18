using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading;
using System.Threading.Tasks;
using PlcBackendApi.Interfaces;
using PlcBackendApi.Entities;
using PlcBackendApi.Data;

namespace PlcBackendApi.Services 
{
    public class PlcMonitorWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<PlcMonitorWorker> _logger;
        private float _lastValue = -9999;

        public PlcMonitorWorker(IServiceScopeFactory scopeFactory, ILogger<PlcMonitorWorker> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("--- WORKER STARTED ---");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using (var scope = _scopeFactory.CreateScope())
                    {
                        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                        var plcService = scope.ServiceProvider.GetRequiredService<IPlcService>();
                        

                        var res = plcService.ReadMachineData();
                        
                        if (Math.Abs(res.Value - _lastValue) > 0.01f)
                        {
                            Console.WriteLine("run here" + res.Value);
                            _logger.LogInformation($"[CHANGE DETECTED] {_lastValue} -> {res.Value}");
                            var logEntry = new Stb_Weight
                            {
                                MachineId = "Weight_Line13",
                                Value = res.Value,
                                Timestamp = DateTime.Now,
                                CreatedAt = DateTime.Now
                            };

                            dbContext.Stb_Weight.Add(logEntry);
                            await dbContext.SaveChangesAsync(stoppingToken);
                            
                            _lastValue = res.Value;
                        }
                        else 
{
    Console.WriteLine($"[BỎ QUA] Giá trị ổn định: {_lastValue} (Không lưu)");
}
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Worker Error: {ex.Message}");
                }

                // Nghỉ 0.5 giây
                await Task.Delay(500, stoppingToken);
            }
        }
    }
}
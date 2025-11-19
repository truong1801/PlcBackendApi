using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading;
using System.Threading.Tasks;
using PlcBackendApi.Interfaces;
using PlcBackendApi.Entities;
using PlcBackendApi.Data;
using PlcBackendApi.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace PlcBackendApi.Services 
{
    public class PlcMonitorWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<PlcMonitorWorker> _logger;
        private readonly IHubContext<PlcHub> _hubContext;
        private float _lastValue = float.MinValue;

        public PlcMonitorWorker(IServiceScopeFactory scopeFactory, ILogger<PlcMonitorWorker> logger,IHubContext<PlcHub> hubContext)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
            _hubContext = hubContext;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("--- PLC Monitor Worker STARTED ---");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using (var scope = _scopeFactory.CreateScope())
                    {
                        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                        var plcService = scope.ServiceProvider.GetRequiredService<IPlcService>();

                        var res = await plcService.ReadMachineData();

                        if (res == null)
                        {
                            _logger.LogWarning("PLC returned null Stb_Weight.");
                        }
                        else if (float.IsNaN(res.Value))
                        {
                            _logger.LogWarning($"PLC returned invalid/NaN value. MachineId={res.MachineId}");
                        }
                        else
                        {
                            if (Math.Abs(res.Value - _lastValue) > 0.01f)
                            {
                                _logger.LogInformation($"[CHANGE DETECTED] {_lastValue} -> {res.Value}");

                                var logEntry = new Stb_Weight
                                {
                                    MachineId = res.MachineId ?? "Weight_Line13",
                                    Value     = res.Value,
                                    Timestamp = DateTime.Now,
                                    CreatedAt = DateTime.Now
                                };

                                dbContext.Stb_Weight.Add(logEntry);
                                await dbContext.SaveChangesAsync(stoppingToken);
                                await _hubContext.Clients.All.SendAsync("weightUpdated", new 
                            {
                                id = logEntry.Id,
                                machineId = logEntry.MachineId,
                                value = logEntry.Value,
                                unit = "g",
                                createdAt = logEntry.CreatedAt
                            });

                            _logger.LogInformation($"[SIGNALR SENT] {_lastValue} -> {res.Value}");

                                _lastValue = res.Value;
                            }
                            else
                            {
Console.WriteLine($"[BỎ QUA] Giá trị ổn định: {_lastValue} (Không lưu)");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Worker Error");
                }
                // Nghỉ 1s
                await Task.Delay(1000, stoppingToken);
            }

            _logger.LogInformation("--- PLC Monitor Worker STOPPED ---");
        }
    }
}
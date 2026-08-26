using System;
using System.Collections.Generic;
using System.Text;

namespace VoltHome.Services.Interfaces;

public interface ISolarEnergyCalculationService
{
    Task CalculateHourAsync(DateTime utcHour, CancellationToken ct);
    Task<double> EstimateStationHourKwhAsync(Guid stationId, DateTime utcHour, CancellationToken ct);
}
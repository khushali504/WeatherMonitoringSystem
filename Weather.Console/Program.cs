using Weather.Abstractions;
using Weather.Core;
using static Weather.Core.WeatherStation;

var subject = WeatherData.Instance;

// Build displays via the Factory
IDisplay current  = WeatherStation.CreateDisplay(DisplayType.CurrentConditions);
IDisplay stats    = WeatherStation.CreateDisplay(DisplayType.Statistics);
IDisplay forecast = WeatherStation.CreateDisplay(DisplayType.Forecast);

// Register any displays that are also observers
foreach (var d in new[] { current, stats, forecast })
{
    if (d is IObserver obs)
        subject.RegisterObserver(obs);
}

// Simulate a few updates
var rng = new Random();
for (int i = 0; i < 5; i++)
{
    subject.GenerateRandomMeasurements(rng);
    await Task.Delay(1000);
}

Console.WriteLine("Press any key to exit...");
Console.ReadKey();

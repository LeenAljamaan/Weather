using Assignment.Models;

namespace Assignment.Services;

public class WeatherService {
    private static List<WeatherLog> _mockDb = new List<WeatherLog>();

    public void SaveWeather(WeatherLog log) {
        log.LogID = _mockDb.Count + 1;
        log.SavedDate = DateTime.Now;
        _mockDb.Add(log); //Writing to DB
    }

    public List<WeatherLog> GetAllLogs() => _mockDb; //Reading from DB

  public void BulkUpdate(List<WeatherLog> updates, string userName) {
    foreach (var update in updates) {
        var existing = _mockDb.FirstOrDefault(x => x.LogID == update.LogID);
        if (existing != null) {

            existing.ChangeLog = $"Edited by {userName} on {DateTime.Now:MM/dd HH:mm}";
            
            existing.Humidity = update.Humidity;
            existing.TempMin = update.TempMin;
            existing.TempMax = update.TempMax;
        }
    }
}
}
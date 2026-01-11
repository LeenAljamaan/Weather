using System.ComponentModel.DataAnnotations;

namespace Assignment.Models;

public class User {
    public int UserID { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
}

public class WeatherLog {
    public int LogID { get; set; }
    public string CityName { get; set; } = string.Empty;
    public int Humidity { get; set; }
    public double TempMin { get; set; }
    public double TempMax { get; set; }
    public DateTime SavedDate { get; set; }
    public string ChangeLog { get; set; } = string.Empty;
}

public class WeatherResponse {
    public MainInfo Main { get; set; } = new();
    public string Name { get; set; } = string.Empty;
}

public class MainInfo {
    public double Temp_Min { get; set; }
    public double Temp_Max { get; set; }
    public int Humidity { get; set; }
}
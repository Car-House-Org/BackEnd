namespace Car_House;

public class WeatherForecast
{
    //This is a test
    public DateOnly Date { get; set; }

    public int TemperatureC { get; set; }

    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
    
    public string testvar;

    public string? Summary { get; set; }
}

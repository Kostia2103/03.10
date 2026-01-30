using Database;
using Microsoft.EntityFrameworkCore;

namespace WeatherStation;

public class Program
{
    public static void Main(string[] args)
    {
        Sensor sensor = new Sensor();
        using (var myContext = new WeatherStationContext())
        {
            myContext.Database.EnsureCreated();
        }
    }
}
using Bogus;
using Microsoft.EntityFrameworkCore;
using WeatherStation;

namespace Database
{
    public class WeatherStationContext : DbContext
    {
        DbSet<User> Users { get; set; }
        DbSet<Sensor> Sensors { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder
                .UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=WeatherStationDatabase;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False")
                .UseSeeding((context, _) =>
                {
                    var users = context.Set<User>().FirstOrDefault();

                    if (users == null)
                    {
                        var userFaker = new Faker<User>();
                        userFaker.RuleFor(x => x.Name, f => f.Name.FullName());
                        var usersToAdd = userFaker.Generate(1000);

                        context.AddRange(usersToAdd);
                        context.SaveChanges();
                    }
                    var sensor = context.Set<Sensor>().FirstOrDefault();

                    if (sensor == null)
                    {
                        var sensorFaker = new Faker<Sensor>();
                        sensorFaker.RuleFor(x => x.Name, f => f.Name.FullName());
                        var usersToAdd = sensorFaker.Generate(1000);

                        context.AddRange(usersToAdd);
                        context.SaveChanges();
                    }


                });
        }
    }
}
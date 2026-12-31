using Microsoft.Extensions.Configuration;
using Banquero.Config;
using Banquero.Systems;

class Program
{
    static void Main(string[] args)
    {
        ConfigurationBuilder ConfigBuilder = new();
        ConfigBuilder.AddJsonFile("appsettings.json");
        IConfigurationRoot Config = ConfigBuilder.Build();
        AppSettings _settings = Config.Get<AppSettings>()
            ?? throw new InvalidOperationException("AppSettings not found in configuration.");

        SimpleWorld world = new SimpleWorld(_settings);
        world.Start();
        world.End();
    }
}

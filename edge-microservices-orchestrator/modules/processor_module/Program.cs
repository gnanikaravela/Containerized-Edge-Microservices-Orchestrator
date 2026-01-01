using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;

namespace processor_module
{
    public class Program
    {
        public static void Main(string[] args)
        {
            IHost host = Host.CreateDefaultBuilder(args)
                .ConfigureServices(services =>
                    services.AddHostedService<ModuleBackgroundService>())
                .Build();

            host.Run();
        }
    }
}

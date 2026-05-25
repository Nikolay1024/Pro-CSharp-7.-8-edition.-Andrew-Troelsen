using AutoLotCoreMvc.DataAccessLayer.DataInitialization;
using AutoLotCoreMvc.DataAccessLayer.EntityFrameworkCore;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace AutoLotCoreMvc.MvcApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            IWebHost webHost = BuildWebHost(args);
            using (IServiceScope serviceScope = webHost.Services.CreateScope())
            {
                IServiceProvider serviceProvider = serviceScope.ServiceProvider;
                AutoLotContext dbContext = serviceProvider.GetRequiredService<AutoLotContext>();
                MyDataInitializer.RecreateDatabase(dbContext);
                MyDataInitializer.InitializeData(dbContext);
            }
            webHost.Run();
        }

        public static IWebHost BuildWebHost(string[] args) =>
            WebHost.CreateDefaultBuilder(args)
            .UseStartup<Startup>()
            .Build();
    }
}

using AutoLotCoreApi.Api.Filters;
using AutoLotCoreApi.DataAccessLayer.EntityFrameworkCore;
using AutoLotCoreApi.DataAccessLayer.Repos;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json.Serialization;

namespace AutoLotCoreApi.Api
{
    public class Startup
    {
        public IConfiguration Configuration { get; }
        readonly IHostingEnvironment HostingEnvironment;

        public Startup(IConfiguration configuration, IHostingEnvironment hostingEnvironment)
        {
            Configuration = configuration;
            HostingEnvironment = hostingEnvironment;
        }

        // Этот метод вызывается исполняющей средой. Используйте его для добавления служб в контейнер Dependency Injection (DI).
        public void ConfigureServices(IServiceCollection services)
        {
            services
                // Регистрация фильтра обработки исключений AutoLotExceptionFilter.
                .AddMvc(config => config.Filters.Add(new AutoLotExceptionFilter(HostingEnvironment)))
                // Перейти от Camel регистра к Pascal регистру при форматировании данных JSON (jsonProperty -> JsonProperty).
                .AddJsonOptions(options => options.SerializerSettings.ContractResolver = new DefaultContractResolver());

            // Метод AddDbContextPool() создает пул классов контекста внутри инфраструктуры DI.
            // Поскольку создание экземпляра контекста затратная операцией, организация пула
            // из нескольких экземпляров способна повысить производительность приложения.
            // Теперь для любых классов, которые имеют в своих конструкторах параметр типа AutoLotContext,
            // контейнер DI предоставит сконфигурированный экземпляр AutoLotContext.
            services.AddDbContextPool<AutoLotContext>(options =>
                options.UseSqlServer(Configuration.GetConnectionString("AutoLotCore"), o => o.EnableRetryOnFailure())
                    .ConfigureWarnings(warnings => warnings.Throw(RelationalEventId.QueryClientEvaluationWarning)));

            // Добавления InventoryRepo в контейнер DI.
            // Теперь для любых классов, которые имеют в своих конструкторах параметр типа IInventoryRepo,
            // контейнер DI будет создавать подходящий экземпляр InventoryRepo.
            services.AddScoped<IInventoryRepo, InventoryRepo>();
        }

        // Этот метод вызывается исполняющей средой. Применяйте его для конфигурирования конвейера запросов HTTP.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseBrowserLink();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
            }

            app.UseStaticFiles();
            app.UseMvc();
        }
    }
}

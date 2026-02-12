using FacialCDP.Application.Interfaces;
using FacialCDP.Application.UseCases;
using FacialCDP.Infrastructure.Devices;
using FacialCDP.Infrastructure.Persistence;
using FacialCDP.Infrastructure.Repositories;
using FacialCDP.Worker;
using Microsoft.EntityFrameworkCore;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((context, services) =>
    {
        services.AddHostedService<Worker>();

        // EF Core
        services.AddDbContext<AppDbContext>(opt =>
            opt.UseSqlServer(context.Configuration.GetConnectionString("Default")));

        services.AddSingleton(sp =>
         {
             var cfg = sp.GetRequiredService<IConfiguration>().GetSection("Hikvision");
             var baseUrl = $"http://{cfg["Ip"]}:{cfg["Port"]}";
             return new HikvisionHttpClient(
                 baseUrl,
                 cfg["Username"]!,
                 cfg["Password"]!);
         });

        services.AddScoped<ControlIdHttpClient>(sp =>
        {
            var cfg = sp.GetRequiredService<IConfiguration>().GetSection("ControlId");

            return new ControlIdHttpClient(
                $"http://{cfg["Ip"]}:{cfg["Port"]}",
                cfg["Username"]!,
                cfg["Password"]!,
                int.Parse(cfg["TimeoutSeconds"]!),
                sp.GetRequiredService<ILogger<ControlIdHttpClient>>()
            );
        });

        // DI
        services.AddScoped<IPessoaRepository, PessoaRepository>();
        services.AddScoped<ITotenRepository, TotenRepository>();
        services.AddScoped<IFacialDevice, HikvisionFacialDevice>();
        services.AddScoped<SincronizarFacialUseCase>();
        services.AddScoped<IFacialDeviceFactory, FacialDeviceFactory>();

    })
    .Build();

await host.RunAsync();

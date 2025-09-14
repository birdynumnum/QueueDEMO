using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using QueueDEMO.AzureQueueStorage;
using QueueDEMO.QueueInterfaces;

//var builder = FunctionsApplication.CreateBuilder(args);

//builder.ConfigureFunctionsWebApplication();

//var host = new HostBuilder()
//    .ConfigureFunctionsWorkerDefaults()
//    .ConfigureServices(services =>
//    {
//        services.AddSingleton<IAzureStorageQueue, AzureStorageQueue>();
//    })
//    .Build();

//host.Run();

//builder.Build().Run();


var host = new HostBuilder()
    .ConfigureFunctionsWebApplication()
    .ConfigureServices(services =>
    {
        // Register your service for injection
        services.AddSingleton<IAzureStorageQueue, AzureStorageQueue>();
    })
    .Build();

host.Run();
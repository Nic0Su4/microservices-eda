using Common.Core.Events;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using Ticketing.Command.Domain.Abstracts;
using Ticketing.Command.Domain.EventModels;

namespace Ticketing.Command.Infrastructure;

public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        BsonClassMap.RegisterClassMap<BaseEvent>();
        BsonClassMap.RegisterClassMap<TicketCreatedEvent>();

        services.AddScoped(typeof(IMongoRepository<>), typeof(IMongoRepository<>));

        services.AddTransient<IEventModelRepository, IEventModelRepository>();

        services.AddTransient<IMongoClient, MongoClient>(sp =>
            new MongoClient(configuration.GetConnectionString("MongoDb")));

        return services;
    }
}
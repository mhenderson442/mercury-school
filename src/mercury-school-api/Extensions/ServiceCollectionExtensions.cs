using MercurySchoolApi.Infrastructure.SqlServer;
using MercurySchoolApi.Repositories;
using MercurySchoolApi.Services;

namespace MercurySchoolApi.Extensions;

public static class ServiceCollectionExtensions
{
	public static IServiceCollection AddMercurySchoolServices(this IServiceCollection services)
	{
		services.AddSingleton<ISqlConnectionFactory, SqlConnectionFactory>();
		services.AddScoped<IAccountRepository, AccountRepository>();
		services.AddScoped<IAccountService, AccountService>();
		services.AddScoped<IPersonRepository, PersonRepository>();
		services.AddScoped<IPersonService, PersonService>();

		return services;
	}
}
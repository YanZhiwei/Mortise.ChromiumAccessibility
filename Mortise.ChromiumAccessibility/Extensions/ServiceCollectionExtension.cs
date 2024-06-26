using Microsoft.Extensions.DependencyInjection;
using Mortise.ChromiumAccessibility.Configurations;
using Tenon.Mapper.AutoMapper.Extensions;

namespace Mortise.ChromiumAccessibility.Extensions;

public static class ServiceCollectionExtension
{
    public static IServiceCollection AddUiaAccessible(this IServiceCollection services,
        Action<ChromiumAccessibleOptions> setupAction)
    {
        if (setupAction == null)
            throw new ArgumentNullException(nameof(setupAction));
        var options = new ChromiumAccessibleOptions();
        setupAction(options);
        services.AddSingleton(options);
        services.AddAutoMapperSetup(typeof(AutoMapperProfile).Assembly);
        return services;
    }
}
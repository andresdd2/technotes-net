using System;
using Microsoft.Extensions.DependencyInjection;
using TECHNOTES.Application.Notes;

namespace TECHNOTES.Application;

public static class DependencyInyection
{
  public static IServiceCollection AddApplication(this IServiceCollection services)
  {
    services.AddMediatR(configuration =>
    {
      configuration.RegisterServicesFromAssembly(typeof(DependencyInyection).Assembly);
    });
    return services;
  }
}
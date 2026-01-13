using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TECHNOTES.Domain.Notes;
using TECHNOTES.Infrastructure.Repositories;

namespace TECHNOTES.Infrastructure;

public static class DependencyInjection
{
  public static IServiceCollection AddInfrastructure
  (
    this IServiceCollection services, 
    IConfiguration configuration
  )
  {
    services.AddDbContext<ApplicationDbContext>
    (
      options => options.UseSqlServer
      (
        configuration.GetConnectionString("DefaultConnection"),
        b => b.MigrationsAssembly("TECHNOTES.Infrastructure")
      )
    );
    services.AddScoped<INoteRepository, NoteRepository>();
    
    return services;
  }
}
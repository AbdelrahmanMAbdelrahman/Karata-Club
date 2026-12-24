using KarataClub.Api;
using KarataClub.Application.Common.Interfaces;
using KarataClub.Infrastructure.Data;
using KarataClub.Infrastructure.Settings;
using MediatR;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Testcontainers.MsSql;

namespace KarataClub.Application.Tests.Common;

public class WebAppFactory : WebApplicationFactory<IAssemblyMarker>, IAsyncLifetime
{
    private readonly MsSqlContainer _dbContainer = new MsSqlBuilder()
        .WithImage("mcr.microsoft.com/mssql/server:2022-latest")
           .WithPortBinding(1433, true)
        .Build();

    public IMediator CreateMediator()
    {
        var serviceScope=Services.CreateScope();
        return serviceScope.ServiceProvider.GetRequiredService<IMediator>();
    }
    public IAppDbContext CreateDbContext() { 
    var serviceScope= Services.CreateScope();
        return serviceScope.ServiceProvider.GetRequiredService<IAppDbContext>();
    }
    public Task InitializeAsync()
    {
        return _dbContainer.StartAsync()
            .ContinueWith(async _ =>
            {
               using var scope= Services.CreateScope();
                var context=scope.ServiceProvider.GetRequiredService<AppDbContext>();
                context.Enrollments.RemoveRange(context.Enrollments);
                context.Subscriptions.RemoveRange(context.Subscriptions);
                context.UploadedFiles.RemoveRange(context.UploadedFiles);
                await context.SaveChangesAsync();

            }).Unwrap();
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await base.DisposeAsync();
        await _dbContainer.DisposeAsync();
    }
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services => {
            //services.RemoveAll<IHostedService>();to prevent any background service
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.AddDbContext<AppDbContext>((sp, options) =>
            {
                options.AddInterceptors(sp.GetServices<ISaveChangesInterceptor>());
                options.UseSqlServer(_dbContainer.GetConnectionString());
            });
            //services.RemoveAll<AppSettings>();
            //services.PostConfigure(options =>
            //{
            //    options.
            //});
        });
        //base.ConfigureWebHost(builder);
    }
}

using System.Security.Cryptography;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Vairas.UserManagement.Business.Options;
using Vairas.UserManagement.Configuration.Options;
using Vairas.UserManagement.Persistence.DataAccess;

namespace Vairas.UserManagement.Tests;

public sealed class TestApiFactory(string connection, DependencyServer server, Guid operatorIdentity)
    : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbContextOptions<VairasDbContext>>();
            services.RemoveAll<Microsoft.EntityFrameworkCore.Infrastructure.IDbContextOptionsConfiguration<VairasDbContext>>();
            services.AddDbContext<VairasDbContext>(o => o.UseVairasPostgres(connection));
            services.Configure<DependencyOptions>(o =>
            {
                o.AuthBaseUrl = o.SchoolBaseUrl = server.Url + "/";
                o.TokenEndpoint = server.Url + "/connect/token";
                o.ClientId = "user-management";
                o.ClientSecret = "test-only";
            });
            services.Configure<OutboxOptions>(o => o.Enabled = false);
            services.Configure<JwtOptions>(o =>
                o.WorkloadClients = new()
                {
                    ["school"] = ["profiles.status.read", "profiles.binding.read", "profiles.names.read"],
                    ["notifications"] = ["profiles.contact.read"],
                    ["vehicle-management"] = ["profiles.binding.read"],
                    ["chat-backend"] = ["profiles.binding.read"],
                    ["operators"] = ["profiles.deactivate", "profiles.bootstrap"],
                }
            );
            services.PostConfigure<JwtBearerOptions>("User", o => ConfigureJwt(o, "vairas-user-management"));
            services.PostConfigure<JwtBearerOptions>("Workload", o =>
                ConfigureJwt(o, "vairas-user-management-internal")
            );
            services.AddSingleton(
                new ProfileAccessOptions
                {
                    PlatformOperatorIdentityIds = [operatorIdentity],
                    BootstrapWorkloads = ["operators"],
                }
            );
        });
    }

    private void ConfigureJwt(JwtBearerOptions o, string audience)
    {
        o.Authority = server.Url;
        o.MetadataAddress = server.Url + "/.well-known/openid-configuration";
        o.RequireHttpsMetadata = false; // Loopback-only test issuer, never application configuration.
        o.ConfigurationManager = new ConfigurationManager<OpenIdConnectConfiguration>(
            o.MetadataAddress,
            new OpenIdConnectConfigurationRetriever(),
            new HttpDocumentRetriever { RequireHttps = false }
        );
        o.TokenValidationParameters.ValidIssuer = server.Url;
        o.TokenValidationParameters.ValidAudience = audience;
    }
}

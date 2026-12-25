using AGPTUG.Data;
using AGPTUG.Data.Repositories.Auth.Implementations;
using AGPTUG.Data.Repositories.Auth.Interfaces;
using AGPTUG.Data.Repositories.GestionUsuarios.Implementations;
using AGPTUG.Data.Repositories.GestionUsuarios.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AGPTUG.Tests.Integration.Data.Auth;

public sealed class AuthDependencyInjectionTests
{
    [Fact]
    public void AddData_CuandoSeResuelvenAuthYUsuarios_MantieneRepositoriosSeparadosPorScope()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] =
                    "Server=(localdb)\\MSSQLLocalDB;Database=AGPTUG_RegistroPruebas;Integrated Security=true"
            })
            .Build();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddData(configuration);
        using var provider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true,
            ValidateOnBuild = true
        });
        using var primerScope = provider.CreateScope();
        using var segundoScope = provider.CreateScope();

        var auth = primerScope.ServiceProvider.GetRequiredService<IAuthRepository>();
        var usuarios = primerScope.ServiceProvider.GetRequiredService<IUsuariosRepository>();

        Assert.IsType<AuthRepository>(auth);
        Assert.IsType<UsuariosRepository>(usuarios);
        Assert.Same(auth, primerScope.ServiceProvider.GetRequiredService<IAuthRepository>());
        Assert.Same(usuarios, primerScope.ServiceProvider.GetRequiredService<IUsuariosRepository>());
        Assert.NotSame(auth, segundoScope.ServiceProvider.GetRequiredService<IAuthRepository>());
        Assert.NotSame(usuarios, segundoScope.ServiceProvider.GetRequiredService<IUsuariosRepository>());
    }
}

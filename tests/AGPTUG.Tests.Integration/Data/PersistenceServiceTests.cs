using AGPTUG.Data.Common.Exceptions;
using AGPTUG.Data.Persistence.Entities.GestionInvestigacion;
using AGPTUG.Data.Services.Persistence.Implementations;
using AGPTUG.Tests.Integration.Data.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace AGPTUG.Tests.Integration.Data;

[Collection("SqlServer")]
[Trait("Category", "Persistence")]
public sealed class PersistenceServiceTests(SqlServerFixture database)
{
    [Fact]
    public async Task ExecuteInTransaction_Exito_ConfirmaCambios()
    {
        var nombre = $"Confirmada {Guid.NewGuid():N}";
        await using (var context = database.CrearContexto())
        {
            var service = new PersistenceService(context, NullLogger<PersistenceService>.Instance);
            var result = await service.ExecuteInTransactionAsync(async () =>
            {
                context.AreasConocimiento.Add(new() { Nombre = nombre });
                await service.SaveChangesAsync();
                return 42;
            });
            Assert.Equal(42, result);
        }
        await using var lectura = database.CrearContexto();
        Assert.True(await lectura.AreasConocimiento.AnyAsync(x => x.Nombre == nombre));
    }

    [Fact]
    public async Task ExecuteInTransaction_ErrorDespuesDeGuardar_RevierteCambios()
    {
        var nombre = $"Revertida {Guid.NewGuid():N}";
        await using (var context = database.CrearContexto())
        {
            var service = new PersistenceService(context, NullLogger<PersistenceService>.Instance);
            await Assert.ThrowsAsync<InvalidOperationException>(() => service.ExecuteInTransactionAsync<int>(async () =>
            {
                context.AreasConocimiento.Add(new() { Nombre = nombre });
                await service.SaveChangesAsync();
                throw new InvalidOperationException("Fallo simulado");
            }));
        }
        await using var lectura = database.CrearContexto();
        Assert.False(await lectura.AreasConocimiento.AnyAsync(x => x.Nombre == nombre));
    }
}

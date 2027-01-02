using AGPTUG.Data.Persistence.Entities.GestionInvestigacion;
using AGPTUG.Data.Persistence.Entities.GestionAcademica;
using AGPTUG.Tests.Integration.Data.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace AGPTUG.Tests.Integration.Data;

[Collection("SqlServer")]
[Trait("Category", "Persistence")]
public sealed class SqlServerConstraintsTests(SqlServerFixture database)
{
    [Fact]
    public async Task Migraciones_CreaBaseDesdeCeroYNoDejaPendientes()
    {
        await using var context = database.CrearContexto();
        Assert.NotEmpty(await context.Database.GetAppliedMigrationsAsync());
        Assert.Empty(await context.Database.GetPendingMigrationsAsync());
    }

    [Fact]
    public async Task Sublinea_ClaveForaneaInexistente_NoSeGuarda()
    {
        await using var context = database.CrearContexto();
        context.SublineasInvestigacion.Add(new() { Descripcion = "Descripción de prueba", Nombre = "Inexistente", LineaInvestigacionId = int.MaxValue });
        await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
    }

    [Fact]
    public async Task Linea_ConSublinea_NoAdmiteBorradoFisico()
    {
        int id;
        await using (var context = database.CrearContexto())
        {
            var linea = new LineaInvestigacion { Nombre = $"Línea {Guid.NewGuid():N}", Descripcion = "Descripción de prueba" };
            context.SublineasInvestigacion.Add(new() { Descripcion = "Descripción de prueba", Nombre = "Hija", LineaInvestigacion = linea });
            await context.SaveChangesAsync();
            id = linea.Id;
        }
        await using var deleting = database.CrearContexto();
        deleting.LineasInvestigacion.Remove(await deleting.LineasInvestigacion.SingleAsync(x => x.Id == id));
        await Assert.ThrowsAsync<DbUpdateException>(() => deleting.SaveChangesAsync());
    }

    [Fact]
    public async Task Sublinea_IndiceCompuesto_RechazaDuplicadoEnMismaLinea()
    {
        await using var context = database.CrearContexto();
        var linea = new LineaInvestigacion { Nombre = $"Línea {Guid.NewGuid():N}", Descripcion = "Descripción de prueba" };
        context.SublineasInvestigacion.Add(new() { Descripcion = "Descripción de prueba", Nombre = "Mismo nombre", LineaInvestigacion = linea });
        await context.SaveChangesAsync();
        context.SublineasInvestigacion.Add(new() { Descripcion = "Descripción de prueba", Nombre = "Mismo nombre", LineaInvestigacionId = linea.Id });
        await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
    }

    [Fact]
    public async Task Sublinea_IndiceCompuesto_PermiteNombreEnLineasDistintas()
    {
        await using var context = database.CrearContexto();
        foreach (var _ in Enumerable.Range(0, 2))
            context.SublineasInvestigacion.Add(new() { Descripcion = "Descripción de prueba", Nombre = "Nombre compartido", LineaInvestigacion = new() { Nombre = $"Línea {Guid.NewGuid():N}", Descripcion = "Descripción de prueba" } });
        await context.SaveChangesAsync();
        Assert.Equal(2, context.ChangeTracker.Entries<SublineaInvestigacion>().Count());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("12345678901")]
    public async Task Estudiante_TelefonoNuloOLargo_NoSeGuarda(string? telefono)
    {
        await using var context = database.CrearContexto();
        context.Estudiantes.Add(new Estudiante
        {
            Persona = new AGPTUG.Data.Persistence.Entities.GestionUsuarios.Persona
            {
                Cedula = "0912345678", Nombres = "Ana", Apellidos = "Pérez",
                CorreoPersonal = $"ana-{Guid.NewGuid():N}@example.test",
                CorreoInstitucional = $"est-{Guid.NewGuid():N}@example.test",
                Telefono = telefono!, CarreraId = 2
            }
        });
        await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
    }
}

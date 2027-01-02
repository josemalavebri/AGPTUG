using AGPTUG.Data.Common.Exceptions;
using AGPTUG.Data.Repositories.GestionInvestigacion.Implementations;
using AGPTUG.Data.Repositories.GestionUsuarios.Implementations;
using AGPTUG.Business.Services.GestionInvestigacion.Implementations;
using AGPTUG.Business.Validations.GestionInvestigacion;
using AGPTUG.Data.Services.Persistence.Implementations;
using AGPTUG.Models.GestionInvestigacion.AreasConocimiento.Request;
using AGPTUG.Models.Common.Query;
using AGPTUG.Tests.Integration.Data.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace AGPTUG.Tests.Integration.Data.GestionInvestigacion;

[Collection("SqlServer")]
[Trait("Category", "Persistence")]
public sealed class AreasConocimientoRepositoryTests(SqlServerFixture database)
{
    [Fact]
    public async Task Create_RecortaNombreYPersisteIdGenerado()
    {
        var nombre = $"Área {Guid.NewGuid():N}";
        int id;
        await using (var context = database.CrearContexto())
        {
            var repository = new AreasConocimientoRepository(context, new PersistenceService(context, NullLogger<PersistenceService>.Instance));
            var response = await repository.CreateAsync(new AreaConocimientoCreateRequestDto { Descripcion = "  Descripción de prueba  ", Nombre = $"  {nombre}  " });
            id = response.Id;
            Assert.True(id > 0);
            Assert.Equal(nombre, response.Nombre);
            Assert.Equal("Descripción de prueba", response.Descripcion);
        }
        await using var lectura = database.CrearContexto();
        Assert.Equal(nombre, (await lectura.AreasConocimiento.SingleAsync(x => x.Id == id)).Nombre);
    }

    [Fact]
    public async Task Update_PersisteNombreYDevuelveFalseSiNoExiste()
    {
        await using var context = database.CrearContexto();
        var repository = new AreasConocimientoRepository(context, new PersistenceService(context, NullLogger<PersistenceService>.Instance));
        var area = await repository.CreateAsync(new() { Descripcion = "  Descripción de prueba  ", Nombre = $"Antes {Guid.NewGuid():N}" });
        var nombre = $"Después {Guid.NewGuid():N}";
        Assert.True(await repository.UpdateAsync(area.Id, new() { Descripcion = "  Descripción de prueba  ", Nombre = $" {nombre} " }));
        Assert.False(await repository.UpdateAsync(int.MaxValue, new() { Descripcion = "  Descripción de prueba  ", Nombre = nombre }));
        await using var lectura = database.CrearContexto();
        Assert.Equal(nombre, (await lectura.AreasConocimiento.SingleAsync(x => x.Id == area.Id)).Nombre);
    }

    [Fact]
    public async Task Deactivate_OcultaSinBorrarYConservaDuplicadosEntreInactivos()
    {
        await using var context = database.CrearContexto();
        var repository = new AreasConocimientoRepository(context, new PersistenceService(context, NullLogger<PersistenceService>.Instance));
        var area = await repository.CreateAsync(new() { Descripcion = "  Descripción de prueba  ", Nombre = $"Área {Guid.NewGuid():N}" });
        Assert.True(await repository.DeactivateAsync(area.Id));
        Assert.Null(await repository.GetByIdAsync(area.Id));
        Assert.DoesNotContain(await repository.GetAllAsync(), x => x.Id == area.Id);
        Assert.False((await context.AreasConocimiento.IgnoreQueryFilters().SingleAsync(x => x.Id == area.Id)).Activo);
        Assert.True(await repository.ExistsByNombreAsync($" {area.Nombre.ToLowerInvariant()} "));
        Assert.False(await repository.ExistsByNombreAsync(area.Nombre, area.Id));
        Assert.False(await repository.DeactivateAsync(area.Id));
        await Assert.ThrowsAsync<PersistenceException>(() => repository.CreateAsync(new() { Descripcion = "  Descripción de prueba  ", Nombre = area.Nombre }));
    }

    [Fact]
    public async Task Deactivate_ConPerfilDocente_DesactivaRelacion()
    {
        await using var context = database.CrearContexto();
        var usuario = await context.UsuarioAsync();
        var repository = new AreasConocimientoRepository(context,
            new PersistenceService(context, NullLogger<PersistenceService>.Instance));
        var area = await repository.CreateAsync(new() { Descripcion = "  Descripción de prueba  ", Nombre = $"Área {Guid.NewGuid():N}" });
        var tipoId = await context.TiposTrabajosTitulacion.Select(t => t.Id).FirstAsync();
        var perfil = await context.Repository<PerfilDocenteRepository>().CreateAsync(new()
        {
            PersonaId = usuario.PersonaId,
            TituloTercerNivel = "Ingeniería",
            TipoTrabajoTitulacionId = tipoId,
            AreasConocimientoIds = [area.Id]
        });
        Assert.NotNull(perfil);

        var service = new AreasConocimientoService(repository,
            new AreasConocimientoBusinessValidator());
        Assert.True(await service.DeleteAsync(area.Id));

        await using var lectura = database.CrearContexto();
        Assert.Empty(await lectura.PerfilesDocentesAreasConocimiento
            .Where(x => x.AreaConocimientoId == area.Id).ToListAsync());
        var relacion = await lectura.PerfilesDocentesAreasConocimiento.IgnoreQueryFilters()
            .SingleAsync(x => x.AreaConocimientoId == area.Id);
        Assert.False(relacion.Activo);
    }

    [Fact]
    public async Task GetAll_OrdenaPorIdEnAmbosSentidosSinRastrearEntidades()
    {
        await using var context = database.CrearContexto();
        var repository = new AreasConocimientoRepository(context, new PersistenceService(context, NullLogger<PersistenceService>.Instance));
        var areas = await repository.GetAllAsync();
        var ascending = await repository.GetAllAsync(new() { Orden = EOrderDirection.Asc });
        var orderedIds = await context.AreasConocimiento.AsNoTracking().OrderByDescending(x => x.Id).Select(x => x.Id).ToListAsync();
        Assert.NotEmpty(areas);
        Assert.Equal(orderedIds, areas.Select(x => x.Id));
        Assert.Equal(orderedIds.AsEnumerable().Reverse(), ascending.Select(x => x.Id));
        Assert.Empty(context.ChangeTracker.Entries());
        Assert.Null(await repository.GetByIdAsync(int.MaxValue));
    }

    [Theory]
    [InlineData(150, true)]
    [InlineData(151, false)]
    public async Task Create_RespetaLongitudEnSqlServer(int length, bool valid)
    {
        await using var context = database.CrearContexto();
        var repository = new AreasConocimientoRepository(context, new PersistenceService(context, NullLogger<PersistenceService>.Instance));
        var nombre = Guid.NewGuid().ToString("N").PadRight(length, 'a');
        if (valid) Assert.True((await repository.CreateAsync(new() { Descripcion = "  Descripción de prueba  ", Nombre = nombre })).Id > 0);
        else await Assert.ThrowsAsync<PersistenceException>(() => repository.CreateAsync(new() { Descripcion = "  Descripción de prueba  ", Nombre = nombre }));
    }
}

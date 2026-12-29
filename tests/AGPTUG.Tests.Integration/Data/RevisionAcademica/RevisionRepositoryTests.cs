using AGPTUG.Data.Repositories.RevisionAcademica.Implementations;
using AGPTUG.Data.Repositories.Dashboard.Implementations;
using AGPTUG.Tests.Integration.Data.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace AGPTUG.Tests.Integration.Data.RevisionAcademica;

[Collection("SqlServer"), Trait("Category", "Persistence")]
public sealed class RevisionRepositoryTests(SqlServerFixture database)
{
    [Fact]
    public async Task Asignaciones_CreaRevisionInicialYObservacion()
    {
        await using var db = database.CrearContexto();
        var data = await db.PropuestaAsync();
        var user = await db.UsuarioAsync();
        var repo = db.Repository<AsignacionesRepository>();
        var asignacion = await repo.CreateAsync(new() { PropuestaId = data.Propuesta, UsuarioId = user.Id });
        Assert.NotNull(asignacion);
        Assert.True(await repo.ExistsAsync(asignacion.Id));
        Assert.True(await repo.ExistsByPropuestaAsync(data.Propuesta));
        Assert.NotNull(await repo.GetByPropuestaAsync(data.Propuesta));
        Assert.Contains(await repo.GetAllAsync(new()), x => x.Id == asignacion.Id);
        Assert.NotNull(await repo.GetByIdAsync(asignacion.Id));
        Assert.True(await db.Revisiones.AnyAsync(x => x.AsignacionId == asignacion.Id && x.VersionPropuestaId == data.Version));
        Assert.Null(await repo.GetByIdAsync(int.MaxValue));
    }

    [Fact]
    public async Task Observaciones_CuandoRevisionInactiva_ConsultaCoherente()
    {
        await using var db = database.CrearContexto();
        var propuesta = await db.PropuestaAsync();
        var usuario = await db.UsuarioAsync();
        var asignacion = await db.Repository<AsignacionesRepository>().CreateAsync(new()
        {
            PropuestaId = propuesta.Propuesta,
            UsuarioId = usuario.Id
        });
        Assert.NotNull(asignacion);
        var revisionId = await db.Revisiones.Where(r => r.AsignacionId == asignacion.Id)
            .Select(r => r.Id).SingleAsync();
        Assert.True(await db.Observaciones.AnyAsync(o => o.RevisionId == revisionId));

        await db.Revisiones.Where(r => r.Id == revisionId)
            .ExecuteUpdateAsync(setters => setters.SetProperty(r => r.Activo, false));

        await using var lectura = database.CrearContexto();
        Assert.Empty(await lectura.Observaciones
            .Where(o => o.RevisionId == revisionId).ToListAsync());
        Assert.Empty(await lectura.Observaciones.Include(o => o.Revision)
            .Where(o => o.RevisionId == revisionId).ToListAsync());
        Assert.True(await lectura.Observaciones.IgnoreQueryFilters()
            .AnyAsync(o => o.RevisionId == revisionId));
    }

    [Fact]
    public async Task Revisiones_ConsultaActualizaYAgregaObservaciones()
    {
        await using var db = database.CrearContexto();
        var data = await db.PropuestaAsync();
        var user = await db.UsuarioAsync();
        var asignacion = await db.Repository<AsignacionesRepository>().CreateAsync(new() { PropuestaId = data.Propuesta, UsuarioId = user.Id });
        var revision = await db.Revisiones.SingleAsync(x => x.AsignacionId == asignacion!.Id);
        var repo = db.Repository<RevisionesRepository>();
        Assert.True(await repo.ExistsAsync(revision.Id));
        Assert.True(await repo.ExistsByVersionAsync(data.Version));
        Assert.NotNull(await repo.GetByIdAsync(revision.Id));
        Assert.NotNull(await repo.GetDetailByAsignacionAsync(asignacion!.Id));
        Assert.Contains(await repo.GetAllAsync(new()), x => x.Id == revision.Id);
        Assert.NotEmpty(await repo.GetAllByUsuarioAsync(user.Id));
        var obs = await repo.CreateObservacionAsync(new() { RevisionId = revision.Id, Contenido = "Observación adicional" });
        Assert.NotNull(obs);
        Assert.Contains(await repo.GetObservacionesAsync(revision.Id), x => x.Contenido == "Observación adicional");
        Assert.True(await repo.UpdateAsync(revision.Id, new() { EstadoRevisionId = 2, EstadoAsignacionId = 2, Observacion = "Actualización" }));
        db.ChangeTracker.Clear();
        Assert.Equal(2, (await db.Revisiones.SingleAsync(x => x.Id == revision.Id)).EstadoRevisionId);
        Assert.False(await repo.UpdateAsync(int.MaxValue, new() { EstadoRevisionId = 2 }));
    }

    [Fact]
    public async Task Revisiones_ListadoDevuelveUltimaPorVersionYRespetaFiltros()
    {
        await using var db = database.CrearContexto();
        var data = await db.PropuestaAsync();
        var user = await db.UsuarioAsync();
        var asignacion = await db.Repository<AsignacionesRepository>().CreateAsync(new() { PropuestaId = data.Propuesta, UsuarioId = user.Id });
        var repo = db.Repository<RevisionesRepository>();
        var nueva = await repo.CreateAsync(asignacion!.Id, new() { VersionPropuestaId = data.Version, EstadoRevisionId = 2, Observacion = "Revisión más reciente" });
        Assert.NotNull(nueva);
        var result = await repo.GetAllAsync(new() { VersionPropuestaId = data.Version });
        Assert.Equal(nueva.Id, Assert.Single(result).Id);
        Assert.Empty(await repo.GetAllAsync(new() { AsignacionId = int.MaxValue }));
    }

    [Fact]
    public async Task Revisiones_CambioRevisor_PersisteEstadoYObservacionEnTransaccion()
    {
        await using var db = database.CrearContexto();
        var data = await db.PropuestaAsync();
        var user = await db.UsuarioAsync();
        var asignacion = await db.Repository<AsignacionesRepository>().CreateAsync(new() { PropuestaId = data.Propuesta, UsuarioId = user.Id });
        var repo = db.Repository<RevisionesRepository>();
        var result = await repo.RequestReviewerChangeAsync(asignacion!.Id, new() { VersionPropuestaId = data.Version, EstadoRevisionId = 1, Observacion = "Solicito cambio" });
        Assert.NotNull(result);
        Assert.Contains(await repo.GetObservacionesAsync(result.Id), x => x.Contenido == "Solicito cambio");
        Assert.Null(await repo.RequestReviewerChangeAsync(int.MaxValue, new()));
    }

    [Fact]
    public async Task PanelesYRevisores_EjecutanProyeccionesConRelacionesReales()
    {
        await using var db = database.CrearContexto();
        var data = await db.PropuestaAsync();
        await using var transaction = await db.Database.BeginTransactionAsync();
        await db.CiclosAcademicos.Where(x => x.EstadoCicloId == 1).ExecuteUpdateAsync(x => x.SetProperty(c => c.EstadoCicloId, 2));
        await db.CiclosAcademicos.Where(x => x.Id == data.Ciclo).ExecuteUpdateAsync(x => x.SetProperty(c => c.EstadoCicloId, 1));
        var user = await db.UsuarioAsync();
        await db.Repository<AsignacionesRepository>().CreateAsync(new() { PropuestaId = data.Propuesta, UsuarioId = user.Id });
        var revisores = db.Repository<RevisoresRepository>();
        Assert.Contains(await revisores.GetAllAsync(), x => x.Id == user.Id);
        Assert.NotNull(await revisores.GetByIdAsync(user.Id));
        var panel = await db.Repository<DashboardAcademicoRepository>().GetDashboardAcademicoAsync();
        Assert.Equal(data.Ciclo, panel.CicloAcademico.Id);
        Assert.Equal(1, panel.Resumen.TotalPropuestas);
        Assert.Equal(1, panel.Resumen.RevisionesPendientes);
        var seguimiento = await db.Repository<SeguimientosRepository>().GetSeguimientoGestionAsync();
        Assert.NotEmpty(seguimiento.Revisores);
        await transaction.RollbackAsync();
    }
}

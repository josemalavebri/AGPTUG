using AGPTUG.Data.Common.Exceptions;
using AGPTUG.Data.Persistence.Entities.GestionAcademica;
using AGPTUG.Data.Repositories.GestionAcademica.Implementations;
using AGPTUG.Tests.Integration.Data.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace AGPTUG.Tests.Integration.Data.GestionAcademica;

[Collection("SqlServer"), Trait("Category", "Persistence")]
public sealed class VersionesConstraintsTests(SqlServerFixture database)
{
    [Theory]
    [InlineData("Docente")]
    [InlineData("Fci")]
    [InlineData("Anterior")]
    public async Task Version_RestriccionesCondicionales_RechazanDatosInvalidos(string condicion)
    {
        await using var db = database.CrearContexto();
        var data = await db.PropuestaAsync();
        var version = await db.VersionesPropuestas.SingleAsync(x => x.Id == data.Version);
        if (condicion == "Docente") { version.TieneDocenteAuspiciante = true; version.DocenteAuspicia = "   "; }
        if (condicion == "Fci") { version.EsProyectoFci = true; version.NombreFci = null; }
        if (condicion == "Anterior") version.NumeroVersion = 2;
        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

    [Fact]
    public async Task Version_IndiceFiltrado_NoPermiteDosActuales()
    {
        await using var db = database.CrearContexto();
        var data = await db.PropuestaAsync();
        db.VersionesPropuestas.Add(new VersionPropuesta { PropuestaId = data.Propuesta, VersionAnteriorId = data.Version, NumeroVersion = 2, SublineaInvestigacionId = 1, Titulo = "Otra", ObjetivoGeneral = "Objetivo", ObjetivosEspecificos = "Específicos", Alcance = "Alcance", EsActual = true });
        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

    [Fact]
    public async Task Version_TextosExtensos_SeConservanSinTruncar()
    {
        await using var db = database.CrearContexto();
        var data = await db.PropuestaAsync();
        var text = new string('a', 10000);
        var version = await db.VersionesPropuestas.SingleAsync(x => x.Id == data.Version);
        version.ObjetivoGeneral = version.ObjetivosEspecificos = version.Alcance = text;
        await db.SaveChangesAsync();
        await using var lectura = database.CrearContexto();
        var saved = await lectura.VersionesPropuestas.SingleAsync(x => x.Id == data.Version);
        Assert.Equal(text, saved.ObjetivoGeneral);
        Assert.Equal(text, saved.ObjetivosEspecificos);
        Assert.Equal(text, saved.Alcance);
    }

    [Fact]
    public async Task Version_ErrorAlCrearSegunda_ConservaAnteriorActualPorRollback()
    {
        int propuesta;
        await using (var db = database.CrearContexto())
        {
            var data = await db.PropuestaAsync();
            propuesta = data.Propuesta;
            await Assert.ThrowsAsync<PersistenceException>(() => db.Repository<VersionesPropuestasRepository>().CreateAsync(propuesta, new() { SublineaInvestigacionId = int.MaxValue, Titulo = "Segunda", ObjetivoGeneral = "Objetivo", ObjetivosEspecificos = "Específicos", Alcance = "Alcance" }));
        }
        await using var lectura = database.CrearContexto();
        var versions = await lectura.VersionesPropuestas.Where(x => x.PropuestaId == propuesta).ToListAsync();
        Assert.True(Assert.Single(versions).EsActual);
    }

    [Fact]
    public async Task Propuesta_ConPiloto_PersisteTodoElAgregado()
    {
        await using var db = database.CrearContexto();
        var data = await db.PropuestaAsync(piloto: true);
        await using var lectura = database.CrearContexto();
        Assert.True(await lectura.Propuestas.AnyAsync(x => x.Id == data.Propuesta));
        Assert.True(await lectura.Propuestas.AnyAsync(x => x.Id == data.Propuesta && x.EsPiloto));
        Assert.True((await lectura.Repository<PropuestasRepository>()
            .GetByIdAsync(data.Propuesta))!.EsPiloto);
        Assert.True(await lectura.ParticipacionesPropuestas.AnyAsync(x => x.PropuestaId == data.Propuesta));
        Assert.True(await lectura.Repository<PilotosRepository>().ExistsAsync(data.Propuesta));
    }

    [Fact]
    public async Task Propuesta_SinPiloto_ConservaIndicadorDesactivado()
    {
        await using var db = database.CrearContexto();
        var data = await db.PropuestaAsync();
        await using var lectura = database.CrearContexto();
        Assert.True(await lectura.Propuestas.AnyAsync(x =>
            x.Id == data.Propuesta && !x.EsPiloto));
    }
}

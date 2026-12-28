using AGPTUG.Data.Persistence.Context;
using AGPTUG.Data.Persistence.Entities.GestionAcademica;
using AGPTUG.Data.Persistence.Entities.GestionUsuarios;
using AGPTUG.Data.Repositories.GestionAcademica.Implementations;
using AGPTUG.Data.Repositories.GestionUsuarios.Implementations;
using AGPTUG.Data.Services.Persistence.Implementations;
using AGPTUG.Data.Services.Persistence.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace AGPTUG.Tests.Integration.Data.Infrastructure;

internal static class RepositoryScenario
{
    public static T Repository<T>(this AGPTUGDbContext context) where T : class
    {
        var persistence = new PersistenceService(context, NullLogger<PersistenceService>.Instance);
        var args = typeof(T).GetConstructors().Single().GetParameters().Select(p =>
            p.ParameterType == typeof(AGPTUGDbContext) ? (object)context :
            p.ParameterType == typeof(IPersistenceService) ? persistence :
            p.ParameterType == typeof(IPasswordHasher<Usuario>) ? new PasswordHasher<Usuario>() :
            throw new InvalidOperationException($"Dependencia de prueba no configurada: {p.ParameterType}"));
        return (T)Activator.CreateInstance(typeof(T), args.ToArray())!;
    }

    public static string Nombre() => Guid.NewGuid().ToString("N");
    public static string Cedula() => Random.Shared.NextInt64(1000000000, 9999999999).ToString();

    public static async Task<Usuario> UsuarioAsync(this AGPTUGDbContext context)
    {
        var carrera = new Carrera { Nombre = Nombre() };
        context.Carreras.Add(carrera);
        await context.SaveChangesAsync();
        var response = await context.Repository<UsuariosRepository>().CreateAsync(new()
        {
            Cedula = Cedula(), Nombres = "Ana", Apellidos = "Pérez", CorreoPersonal = Nombre() + "@example.test",
            Telefono = "0912345678", CarreraId = carrera.Id, RolesIds = [1], Password = "Clave123"
        });
        return await context.Usuarios.Include(x => x.Persona).SingleAsync(x => x.Id == response!.Id);
    }

    public static async Task<(int Ciclo, int Estudiante, int Propuesta, int Version)> PropuestaAsync(this AGPTUGDbContext context, bool piloto = false)
    {
        var ciclo = new CicloAcademico { Nombre = Nombre(), FechaInicio = new(2026, 1, 1), FechaFin = new(2026, 12, 31), EstadoCicloId = 2 };
        var cedula = Cedula();
        var correo = Nombre() + "@example.test";
        var estudiante = new Estudiante
        {
            Persona = new Persona
            {
                Cedula = cedula, Nombres = "Ana", Apellidos = "Pérez",
                CorreoPersonal = correo, CorreoInstitucional = correo, Telefono = "0912345678",
                Carrera = new() { Nombre = Nombre() }
            }
        };
        context.AddRange(ciclo, estudiante);
        await context.SaveChangesAsync();
        var response = await context.Repository<PropuestasRepository>().CreateAsync(ciclo.Id, new()
        {
            EstudiantesIds = [estudiante.Id], SublineaInvestigacionId = 1, Titulo = "Propuesta " + Nombre(),
            ObjetivoGeneral = "Objetivo", ObjetivosEspecificos = "Específicos", Alcance = "Alcance", EsPiloto = piloto
        });
        var version = await context.VersionesPropuestas.SingleAsync(x => x.PropuestaId == response!.Id && x.EsActual);
        return (ciclo.Id, estudiante.Id, response!.Id, version.Id);
    }
}

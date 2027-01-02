using AGPTUG.Business.Services.GestionUsuarios.Interfaces;
using AGPTUG.Models.Common.Query;
using AGPTUG.Models.GestionUsuarios.PerfilDocente.Request;
using AGPTUG.Models.GestionUsuarios.PerfilDocente.Response;
using AGPTUG.Models.GestionUsuarios.PerfilUsuario.Response.Options;

namespace AGPTUG.Tests.Integration.Api.Infrastructure;

public sealed class PerfilDocenteServiceDouble : IPerfilDocenteService
{
    public int? PersonaReactivadaId { get; private set; }

    public Task ReactivarAsync(int personaId, CancellationToken cancellationToken)
    {
        PersonaReactivadaId = personaId;
        return Task.CompletedTask;
    }

    public Task<List<PerfilDocenteListResponseDto>> GetAllAsync(OrderQueryDto? query = null) => throw new NotSupportedException();
    public Task<PerfilDocenteDetailResponseDto?> GetByIdAsync(int id) => throw new NotSupportedException();
    public Task<List<PersonaDisponibleResponseDto>> GetPersonasDisponiblesAsync() => throw new NotSupportedException();
    public Task<List<TipoTrabajoTitulacionOptionDto>> GetTiposTrabajoTitulacionAsync() => throw new NotSupportedException();
    public Task<PerfilDocenteResponseDto?> CreateAsync(PerfilDocenteCreateRequestDto request) => throw new NotSupportedException();
    public Task<PerfilDocenteResponseDto?> UpdateAsync(int id, PerfilDocenteUpdateRequestDto request) => throw new NotSupportedException();
    public Task<bool> DeleteAsync(int id) => throw new NotSupportedException();
    public Task<bool> ExistsAsync(int id) => throw new NotSupportedException();
}

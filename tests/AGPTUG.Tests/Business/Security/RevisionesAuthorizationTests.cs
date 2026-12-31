using AGPTUG.Business.Common.Exceptions;
using AGPTUG.Business.Services.RevisionAcademica.Implementations;
using AGPTUG.Business.Validations.RevisionAcademica.Revisiones;
using AGPTUG.Data.Repositories.GestionAcademica.Interfaces;
using AGPTUG.Data.Repositories.RevisionAcademica.Interfaces;
using AGPTUG.Models.GestionAcademica.Propuestas.Request;
using AGPTUG.Models.GestionAcademica.Propuestas.Response;
using AGPTUG.Models.Common.Query;
using AGPTUG.Models.RevisionAcademica.Asignaciones.Request;
using AGPTUG.Models.RevisionAcademica.Asignaciones.Response;
using AGPTUG.Models.RevisionAcademica.Revisiones.Request;
using AGPTUG.Models.RevisionAcademica.Revisiones.Response;
using AGPTUG.Shared.Enums;

namespace AGPTUG.Tests.Unit.Business.Security;

public sealed class RevisionesAuthorizationTests
{
    [Fact]
    public async Task GetDetailByAsignacion_AsignacionAjena_Devuelve403SinConsultarDetalle()
    {
        var revisiones = new RevisionesRepositoryDouble();
        var service = CrearService(revisiones);

        var error = await Assert.ThrowsAsync<BusinessException>(() =>
            service.GetDetailByAsignacionAsync(4, 2));

        Assert.Equal(ErrorCode.Forbidden, error.Code);
        Assert.Equal(0, revisiones.DetallesConsultados);
    }

    [Fact]
    public async Task GetDetailByAsignacion_AsignacionPropia_ConsultaDetalle()
    {
        var revisiones = new RevisionesRepositoryDouble();
        var service = CrearService(revisiones);

        await service.GetDetailByAsignacionAsync(4, 1);

        Assert.Equal(1, revisiones.DetallesConsultados);
    }

    [Fact]
    public async Task GetDetailByAsignacion_SinRestriccionDePropietario_ConsultaDetalle()
    {
        var revisiones = new RevisionesRepositoryDouble();
        var service = CrearService(revisiones);

        await service.GetDetailByAsignacionAsync(4, null);

        Assert.Equal(1, revisiones.DetallesConsultados);
    }

    [Fact]
    public async Task Create_VersionDeOtraPropuesta_RechazaAntesDeEscribir()
    {
        var revisiones = new RevisionesRepositoryDouble();
        var service = CrearService(revisiones);

        var error = await Assert.ThrowsAsync<BusinessException>(() =>
            service.CreateAsync(4, new RevisionCreateRequestDto
            {
                VersionPropuestaId = 50,
                EstadoRevisionId = 1,
                Observacion = "Observación de prueba"
            }, 1));

        Assert.Equal(ErrorCode.BadRequest, error.Code);
        Assert.Equal(0, revisiones.Creaciones);
    }

    [Fact]
    public async Task Create_AsignacionPropiaYVersionCorrecta_PermiteEscritura()
    {
        var revisiones = new RevisionesRepositoryDouble();
        var service = CrearService(revisiones, versionPertenece: true);

        await service.CreateAsync(4, new RevisionCreateRequestDto
        {
            VersionPropuestaId = 50,
            EstadoRevisionId = 1,
            Observacion = "Observación de prueba"
        }, 1);

        Assert.Equal(1, revisiones.Creaciones);
    }

    private static RevisionesService CrearService(
        RevisionesRepositoryDouble revisiones,
        bool versionPertenece = false) =>
        new(revisiones, new VersionesRepositoryDouble(versionPertenece),
            new AsignacionesRepositoryDouble(),
            new RevisionesBusinessValidator());

    private sealed class AsignacionesRepositoryDouble : IAsignacionesRepository
    {
        public Task<AsignacionDetailResponseDto?> GetByIdAsync(int id) =>
            Task.FromResult<AsignacionDetailResponseDto?>(new()
            {
                Id = id, UsuarioId = 1, PropuestaId = 10
            });
        public Task<List<AsignacionListResponseDto>> GetAllAsync(AsignacionQueryDto query) => throw new NotImplementedException();
        public Task<AsignacionDetailResponseDto?> GetByPropuestaAsync(int propuestaId) => throw new NotImplementedException();
        public Task<AsignacionDetailResponseDto?> CreateAsync(AsignacionCreateRequestDto request) => throw new NotImplementedException();
        public Task<bool> ExistsAsync(int id) => throw new NotImplementedException();
        public Task<bool> ExistsByPropuestaAsync(int propuestaId) => throw new NotImplementedException();
        public Task<bool> HasRevisionsByPropuestaAsync(int propuestaId) => throw new NotImplementedException();
    }

    private sealed class VersionesRepositoryDouble(bool versionPertenece)
        : IVersionesPropuestasRepository
    {
        public Task<bool> BelongsToPropuestaAsync(int versionId, int propuestaId) =>
            Task.FromResult(versionPertenece && versionId == 50 && propuestaId == 10);
        public Task<List<VersionPropuestaResponseDto>> GetAllByPropuestaAsync(int propuestaId) => throw new NotImplementedException();
        public Task<VersionPropuestaResponseDto?> GetByIdAsync(int id) => throw new NotImplementedException();
        public Task<VersionPropuestaResponseDto?> CreateAsync(int propuestaId, VersionPropuestaCreateRequestDto request) => throw new NotImplementedException();
        public Task<bool> ExistsAsync(int id) => throw new NotImplementedException();
        public Task<bool> HasCurrentVersionAsync(int propuestaId) => throw new NotImplementedException();
    }

    private sealed class RevisionesRepositoryDouble : IRevisionesRepository
    {
        public int DetallesConsultados { get; private set; }
        public int Creaciones { get; private set; }
        public Task<RevisionDetailResponseDto?> GetDetailByAsignacionAsync(int asignacionId)
        {
            DetallesConsultados++;
            return Task.FromResult<RevisionDetailResponseDto?>(new());
        }
        public Task<RevisionResponseDto?> CreateAsync(int asignacionId, RevisionCreateRequestDto request)
        {
            Creaciones++;
            return Task.FromResult<RevisionResponseDto?>(new());
        }
        public Task<List<RevisionResponseDto>> GetAllAsync(RevisionQueryDto query) => throw new NotImplementedException();
        public Task<List<RevisionListResponseDto>> GetAllByUsuarioAsync(int usuarioId, OrderQueryDto? query = null) => throw new NotImplementedException();
        public Task<RevisionResponseDto?> GetByIdAsync(int id) => throw new NotImplementedException();
        public Task<RevisionResponseDto?> RequestReviewerChangeAsync(int asignacionId, RevisionCreateRequestDto request) => throw new NotImplementedException();
        public Task<bool> UpdateAsync(int id, RevisionUpdateRequestDto request) => throw new NotImplementedException();
        public Task<bool> ExistsAsync(int id) => throw new NotImplementedException();
        public Task<bool> ExistsByVersionAsync(int versionPropuestaId) => throw new NotImplementedException();
        public Task<List<ObservacionResponseDto>> GetObservacionesAsync(int revisionId) => throw new NotImplementedException();
        public Task<ObservacionResponseDto?> CreateObservacionAsync(ObservacionCreateRequestDto request) => throw new NotImplementedException();
    }
}

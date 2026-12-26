namespace AGPTUG.Business.Services.GestionAcademica.Implementations;

public class EstudiantesService : IEstudiantesService
{
    private readonly IAutorizadorOperaciones _autorizador;
    private readonly IEstudiantesRepository _estudianteRepository;
    private readonly IEstudiantesBusinessValidator _validator;

    public EstudiantesService(
        IEstudiantesRepository estudianteRepository,
        IEstudiantesBusinessValidator validator,
        IAutorizadorOperaciones autorizador)
    {
        _autorizador = autorizador;
        _estudianteRepository = estudianteRepository;
        _validator = validator;
    }

    public async Task<List<EstudianteListResponseDto>> GetAllAsync(
        UsuarioActor actor,
        EstudianteQueryDto query)
    {
        _autorizador.Require(actor, Modulo.Estudiantes, Accion.Consultar);
        return await _estudianteRepository.GetAllAsync(query);
    }

    public async Task<EstudianteDetailResponseDto?> GetByIdAsync(
        UsuarioActor actor,
        int id)
    {
        _autorizador.Require(actor, Modulo.Estudiantes, Accion.Consultar);
        var estudiante = await _estudianteRepository.GetByIdAsync(id);

        _validator.ValidateExists(estudiante);

        return estudiante;
    }

    public async Task<EstudianteResponseDto?> GetByCedulaAsync(
        UsuarioActor actor,
        string cedula)
    {
        _autorizador.Require(actor, Modulo.Estudiantes, Accion.Consultar);
        var estudiante =
            await _estudianteRepository.GetByCedulaAsync(cedula);

        _validator.ValidateExistsByCedula(estudiante);

        return estudiante;
    }

    public async Task<EstudianteResponseDto?> CreateAsync(
        UsuarioActor actor,
        EstudianteCreateRequestDto request)
    {
        _autorizador.Require(actor, Modulo.Estudiantes, Accion.Crear);
        _validator.ValidateCreate(request);

        var estudiante =
            await _estudianteRepository.CreateAsync(request);

        _validator.ValidateCreateResult(estudiante);

        return estudiante;
    }

    public async Task<EstudianteResponseDto?> UpdateAsync(
        UsuarioActor actor,
        int id,
        EstudianteUpdateRequestDto request)
    {
        _autorizador.Require(actor, Modulo.Estudiantes, Accion.Editar);
        var estudianteExistente =
            await _estudianteRepository.GetByIdAsync(id);

        _validator.ValidateExists(estudianteExistente);
        _validator.ValidateUpdate(request);

        var estudianteActualizado =
            await _estudianteRepository.UpdateAsync(id, request);

        _validator.ValidateUpdateResult(estudianteActualizado);

        return estudianteActualizado;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _estudianteRepository.ExistsAsync(id);
    }

    public async Task<bool> ExistsByCedulaAsync(string cedula)
    {
        return await _estudianteRepository.ExistsByCedulaAsync(cedula);
    }

    public async Task<bool> HasParticipationInCycleAsync(
        int estudianteId,
        int cicloAcademicoId)
    {
        return await _estudianteRepository.HasParticipationInCycleAsync(
            estudianteId,
            cicloAcademicoId);
    }
}

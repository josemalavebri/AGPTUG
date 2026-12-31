using AGPTUG.Models.GestionAcademica.Propuestas.Request;
using AGPTUG.Web.Infrastructure.Validations.GestionAcademica.Propuestas;

namespace AGPTUG.Tests.Unit.Web.Validations.GestionAcademica.Propuestas;

public sealed class PropuestaUpdateRequestValidatorTests
{
    private static PropuestaUpdateRequestDto CrearSolicitudValida() => new()
    {
        SublineaInvestigacionId = 1,
        Titulo = "Texto válido",
        Documento = null,
        ObjetivoGeneral = "Texto válido",
        ObjetivosEspecificos = "Texto válido",
        Alcance = "Texto válido",
        EstudiantesIds = [1],
        PropuestaPilotoAntecedenteId = null,
        DocenteAuspicia = "",
        NombreFci = null,
    };

    [Fact]
    public void Validate_SolicitudValida_SinErrores()
    {
        var result = new PropuestaUpdateRequestValidator().Validate(CrearSolicitudValida());
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_SublineaInvestigacionIdCero_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.SublineaInvestigacionId = 0;
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "SublineaInvestigacionId" || error.PropertyName.StartsWith("SublineaInvestigacionId[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_SublineaInvestigacionIdNegativo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.SublineaInvestigacionId = -1;
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "SublineaInvestigacionId" || error.PropertyName.StartsWith("SublineaInvestigacionId[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_SublineaInvestigacionIdPositivo_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.SublineaInvestigacionId = 1;
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_TituloNulo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Titulo = null!;
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Titulo" || error.PropertyName.StartsWith("Titulo[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_TituloVacio_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Titulo = "";
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Titulo" || error.PropertyName.StartsWith("Titulo[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_TituloEspacios_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Titulo = "   ";
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Titulo" || error.PropertyName.StartsWith("Titulo[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_TituloLimite_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.Titulo = new string('a', 250);
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_TituloExcedeLimite_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Titulo = new string('a', 251);
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Titulo" || error.PropertyName.StartsWith("Titulo[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_DocumentoNulo_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.Documento = null!;
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_DocumentoVacio_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.Documento = "";
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_DocumentoEspacios_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.Documento = "   ";
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_DocumentoLimite_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.Documento = new string('a', 500);
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_DocumentoExcedeLimite_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Documento = new string('a', 501);
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Documento" || error.PropertyName.StartsWith("Documento[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ObjetivoGeneralVacio_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.ObjetivoGeneral = "";
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "ObjetivoGeneral" || error.PropertyName.StartsWith("ObjetivoGeneral[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ObjetivoGeneralNulo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.ObjetivoGeneral = null!;
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "ObjetivoGeneral" || error.PropertyName.StartsWith("ObjetivoGeneral[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ObjetivoGeneralEspacios_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.ObjetivoGeneral = "   ";
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "ObjetivoGeneral" || error.PropertyName.StartsWith("ObjetivoGeneral[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ObjetivoGeneralTextoExtenso_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.ObjetivoGeneral = new string('a', 10000);
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_ObjetivosEspecificosVacio_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.ObjetivosEspecificos = "";
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "ObjetivosEspecificos" || error.PropertyName.StartsWith("ObjetivosEspecificos[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ObjetivosEspecificosNulo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.ObjetivosEspecificos = null!;
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "ObjetivosEspecificos" || error.PropertyName.StartsWith("ObjetivosEspecificos[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ObjetivosEspecificosEspacios_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.ObjetivosEspecificos = "   ";
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "ObjetivosEspecificos" || error.PropertyName.StartsWith("ObjetivosEspecificos[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_ObjetivosEspecificosTextoExtenso_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.ObjetivosEspecificos = new string('a', 10000);
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_AlcanceVacio_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Alcance = "";
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Alcance" || error.PropertyName.StartsWith("Alcance[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_AlcanceNulo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Alcance = null!;
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Alcance" || error.PropertyName.StartsWith("Alcance[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_AlcanceEspacios_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.Alcance = "   ";
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "Alcance" || error.PropertyName.StartsWith("Alcance[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_AlcanceTextoExtenso_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.Alcance = new string('a', 10000);
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_EstudiantesIdsNulo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.EstudiantesIds = null!;
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "EstudiantesIds" || error.PropertyName.StartsWith("EstudiantesIds[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_EstudiantesIdsVacio_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.EstudiantesIds = [];
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "EstudiantesIds" || error.PropertyName.StartsWith("EstudiantesIds[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_EstudiantesIdsIdCero_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.EstudiantesIds = [0];
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "EstudiantesIds" || error.PropertyName.StartsWith("EstudiantesIds[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_EstudiantesIdsIdNegativo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.EstudiantesIds = [-1];
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "EstudiantesIds" || error.PropertyName.StartsWith("EstudiantesIds[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_EstudiantesIdsDosElementos_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.EstudiantesIds = [1, 2];
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_EstudiantesIdsDuplicados_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.EstudiantesIds = [1, 1];
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "EstudiantesIds" || error.PropertyName.StartsWith("EstudiantesIds[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_EstudiantesIdsTresElementos_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.EstudiantesIds = [1, 2, 3];
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "EstudiantesIds" || error.PropertyName.StartsWith("EstudiantesIds[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_PilotoIdCero_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.PropuestaPilotoAntecedenteId = 0;
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "PropuestaPilotoAntecedenteId" || error.PropertyName.StartsWith("PropuestaPilotoAntecedenteId[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_PilotoIdNegativo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.PropuestaPilotoAntecedenteId = -1;
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "PropuestaPilotoAntecedenteId" || error.PropertyName.StartsWith("PropuestaPilotoAntecedenteId[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_PilotoIdPositivo_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.PropuestaPilotoAntecedenteId = 1;
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_PilotoIdNulo_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.PropuestaPilotoAntecedenteId = null;
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_DocenteAuspiciaNulo_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.DocenteAuspicia = null!;
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "DocenteAuspicia" || error.PropertyName.StartsWith("DocenteAuspicia[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_DocenteAuspiciaLimite_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.DocenteAuspicia = new string('a', 150);
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_DocenteAuspiciaExcedeLimite_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.DocenteAuspicia = new string('a', 151);
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "DocenteAuspicia" || error.PropertyName.StartsWith("DocenteAuspicia[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_DocenteAuspiciaRequeridoConIndicador_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.DocenteAuspicia = "";
        request.TieneDocenteAuspiciante = true;
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "DocenteAuspicia" || error.PropertyName.StartsWith("DocenteAuspicia[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_DocenteAuspiciaValidoConIndicador_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.DocenteAuspicia = "Docente";
        request.TieneDocenteAuspiciante = true;
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Theory]
    [InlineData("Docente 2")]
    [InlineData("Docente ٢")]
    public void Validate_DocenteAuspiciaConNumero_ErrorDeCampo(string nombre)
    {
        var request = CrearSolicitudValida();
        request.TieneDocenteAuspiciante = true;
        request.DocenteAuspicia = nombre;

        var result = new PropuestaUpdateRequestValidator().Validate(request);

        Assert.Contains(result.Errors, error => error.PropertyName == "DocenteAuspicia" &&
            error.ErrorMessage == "El nombre del docente auspiciante no puede contener números.");
    }

    [Fact]
    public void Validate_NombreFciNulo_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.NombreFci = null!;
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_NombreFciVacio_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.NombreFci = "";
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_NombreFciEspacios_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.NombreFci = "   ";
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_NombreFciLimite_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.NombreFci = new string('a', 200);
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }

    [Fact]
    public void Validate_NombreFciExcedeLimite_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.NombreFci = new string('a', 201);
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "NombreFci" || error.PropertyName.StartsWith("NombreFci[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_NombreFciRequeridoConIndicador_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.NombreFci = null;
        request.EsProyectoFci = true;
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "NombreFci" || error.PropertyName.StartsWith("NombreFci[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_NombreFciVacioConIndicador_ErrorDeCampo()
    {
        var request = CrearSolicitudValida();
        request.NombreFci = "   ";
        request.EsProyectoFci = true;
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.Contains(result.Errors, error => error.PropertyName == "NombreFci" || error.PropertyName.StartsWith("NombreFci[", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_NombreFciValidoConIndicador_SinErrores()
    {
        var request = CrearSolicitudValida();
        request.NombreFci = "Proyecto";
        request.EsProyectoFci = true;
        var result = new PropuestaUpdateRequestValidator().Validate(request);
        Assert.True(result.IsValid, string.Join("; ", result.Errors));
    }
}

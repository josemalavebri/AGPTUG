using AGPTUG.Models.GestionInvestigacion.AreasConocimiento.Request;
using AGPTUG.Web.Infrastructure.Validations.GestionInvestigacion.AreasConocimiento;

namespace AGPTUG.Tests.Unit.Web.Validations.GestionInvestigacion.AreasConocimiento;

public sealed class AreaConocimientoValidatorsTests
{
    [Theory]
    [InlineData("Ciencias de datos")]
    [InlineData("A")]
    public void Create_WhenNombreIsValid_HasNoErrors(string nombre)
    {
        var result = new AreaConocimientoCreateRequestValidator()
            .Validate(new AreaConocimientoCreateRequestDto { Descripcion = "Descripción válida", Nombre = nombre });

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WhenNombreIsEmpty_ReturnsNombreError(string nombre)
    {
        var result = new AreaConocimientoCreateRequestValidator()
            .Validate(new AreaConocimientoCreateRequestDto { Descripcion = "Descripción válida", Nombre = nombre });

        Assert.Contains(result.Errors, error => error.PropertyName == "Nombre");
    }

    [Fact]
    public void Create_WhenNombreExceedsMaximumLength_ReturnsNombreError()
    {
        var result = new AreaConocimientoCreateRequestValidator()
            .Validate(new AreaConocimientoCreateRequestDto { Descripcion = "Descripción válida", Nombre = new string('a', 151) });

        Assert.Contains(result.Errors, error => error.PropertyName == "Nombre");
    }

    [Fact]
    public void Update_WhenNombreIsValid_HasNoErrors()
    {
        var result = new AreaConocimientoUpdateRequestValidator()
            .Validate(new AreaConocimientoUpdateRequestDto { Descripcion = "Descripción válida", Nombre = new string('a', 150) });

        Assert.True(result.IsValid);
    }
}

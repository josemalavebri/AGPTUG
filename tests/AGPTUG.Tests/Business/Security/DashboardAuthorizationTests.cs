using AGPTUG.Business.Common.Exceptions;
using AGPTUG.Business.Security;
using AGPTUG.Business.Services.Dashboard.Implementations;
using AGPTUG.Data.Repositories.Dashboard.Interfaces;
using AGPTUG.Models.Dashboard.Academico;
using AGPTUG.Shared.Enums;
using AGPTUG.Shared.Security;

namespace AGPTUG.Tests.Unit.Business.Security;

public sealed class DashboardAuthorizationTests
{
    [Fact]
    public async Task Revisor_NoConsultaRepositorio()
    {
        var repository = new DashboardRepositoryDouble();
        var service = new DashboardAcademicoService(
            repository, new AutorizadorOperaciones());

        var error = await Assert.ThrowsAsync<BusinessException>(() =>
            service.GetDashboardAcademicoAsync(Actor(Role.Revisor)));

        Assert.Equal(ErrorCode.Forbidden, error.Code);
        Assert.Equal(0, repository.Reads);
    }

    [Fact]
    public async Task Coordinador_ConsultaRepositorio()
    {
        var repository = new DashboardRepositoryDouble();
        var service = new DashboardAcademicoService(
            repository, new AutorizadorOperaciones());

        await service.GetDashboardAcademicoAsync(Actor(Role.Coordinador));

        Assert.Equal(1, repository.Reads);
    }

    private static UsuarioActor Actor(Role role) =>
        new(1, new HashSet<Role> { role });

    private sealed class DashboardRepositoryDouble : IDashboardAcademicoRepository
    {
        public int Reads { get; private set; }

        public Task<DashboardAcademicoResponseDto> GetDashboardAcademicoAsync()
        {
            Reads++;
            return Task.FromResult(new DashboardAcademicoResponseDto());
        }
    }
}

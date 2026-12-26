using AGPTUG.Shared.Enums;

namespace AGPTUG.Shared.Security;

public sealed record UsuarioActor(int Id, IReadOnlySet<Role> Roles);

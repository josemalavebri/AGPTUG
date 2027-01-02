# Gestión de usuarios y Perfil Docente

Administrador, Coordinador y Dev pueden consultar el listado de Usuarios y reactivar perfiles docentes. Crear, editar y dar de baja cuentas o perfiles docentes se reserva a Administrador y Dev. Revisor no tiene acceso a estas operaciones de gestión.

En el listado de Usuarios, un perfil docente dado de baja aparece como **Inactivo**. Su acción **Reactivar perfil docente** recupera el mismo registro sin modificar sus datos académicos ni abrir el formulario de alta. Para reactivarlo, la persona y su cuenta deben seguir activas.

La reactivación usa `PUT /api/PerfilDocente/personas/{personaId}/reactivar`, sin cuerpo. Se autoriza con `AdministradorCoordinador` y devuelve `204 No Content` al completarse, o `404 Not Found` si no existe un perfil para una persona con cuenta activa. El alta, la edición y la baja conservan `SoloAdministrador`. El comportamiento de sesión ausente o acceso denegado se describe en [Contratos y seguridad](../guias/contratos-y-seguridad.md#sesión-ausente-o-acceso-denegado).

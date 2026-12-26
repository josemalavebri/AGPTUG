-- Catálogos académicos y de investigación
SELECT * FROM [AreasConocimiento];
SELECT * FROM [Carreras];
SELECT * FROM [CiclosAcademicos];
SELECT * FROM [EstadosCiclo];
SELECT * FROM [LineasInvestigacion];
SELECT * FROM [SublineasInvestigacion];
SELECT * FROM [TiposTrabajosTitulacion];

-- Personas y usuarios
SELECT * FROM [Estudiantes];
SELECT * FROM [PerfilesDocentes];
SELECT * FROM [PerfilesDocentesAreasConocimiento];
SELECT * FROM [Personas];
SELECT * FROM [Roles];
SELECT * FROM [Usuarios];
SELECT * FROM [UsuariosRoles];

-- Propuestas y pilotos
SELECT * FROM [ParticipacionesPropuestas];
SELECT * FROM [Pilotos];
SELECT * FROM [Propuestas];
SELECT * FROM [VersionesPropuestas];

-- Asignaciones y revisiones
SELECT * FROM [Asignaciones];
SELECT * FROM [EstadosAsignaciones];
SELECT * FROM [EstadosRevisiones];
SELECT * FROM [Observaciones];
SELECT * FROM [Revisiones];
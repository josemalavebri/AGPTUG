
// System
global using System.Data.Common;
global using System.Linq.Expressions;

// Microsoft
global using Microsoft.AspNetCore.Identity;
global using Microsoft.EntityFrameworkCore;
global using Microsoft.EntityFrameworkCore.Design;
global using Microsoft.EntityFrameworkCore.Metadata.Builders;
global using Microsoft.Extensions.Configuration;
global using Microsoft.Extensions.DependencyInjection;
global using Microsoft.Extensions.Logging;

// AGPTUG - Data
global using AGPTUG.Data.Common.Const;
global using AGPTUG.Data.Common.Exceptions;
global using AGPTUG.Data.Persistence.Context;
global using AGPTUG.Data.Persistence.Entities.GestionAcademica.CiclosAcademicos;
global using AGPTUG.Data.Persistence.Entities.GestionAcademica.Carreras;
global using AGPTUG.Data.Persistence.Entities.GestionAcademica.Estudiantes;
global using AGPTUG.Data.Persistence.Entities.GestionAcademica.Investigaciones;
global using AGPTUG.Data.Persistence.Entities.GestionAcademica.Pilotos;
global using AGPTUG.Data.Persistence.Entities.GestionAcademica.Propuestas;
global using AGPTUG.Data.Persistence.Entities.GestionAcademica.TiposTrabajosTitulacion;
global using AGPTUG.Data.Persistence.Entities.GestionAcademica.Usuarios;
global using AGPTUG.Data.Persistence.Entities.RevisionAcademica.Revisiones;
global using AGPTUG.Data.Persistence.Extension;
global using AGPTUG.Data.Repositories.Auth.Implementations;
global using AGPTUG.Data.Repositories.Auth.Interfaces;
global using AGPTUG.Data.Repositories.Dashboard.Implementations;
global using AGPTUG.Data.Repositories.Dashboard.Interfaces;
global using AGPTUG.Data.Repositories.GestionAcademica.CiclosAcademicos.Implementations;
global using AGPTUG.Data.Repositories.GestionAcademica.CiclosAcademicos.Interfaces;
global using AGPTUG.Data.Repositories.GestionAcademica.Estudiantes.Implementations;
global using AGPTUG.Data.Repositories.GestionAcademica.Estudiantes.Interfaces;
global using AGPTUG.Data.Repositories.GestionAcademica.Investigaciones.Implementations;
global using AGPTUG.Data.Repositories.GestionAcademica.Investigaciones.Interfaces;
global using AGPTUG.Data.Repositories.GestionAcademica.Pilotos.Implementations;
global using AGPTUG.Data.Repositories.GestionAcademica.Pilotos.Interfaces;
global using AGPTUG.Data.Repositories.GestionAcademica.Propuestas.Implementations;
global using AGPTUG.Data.Repositories.GestionAcademica.Propuestas.Interfaces;
global using AGPTUG.Data.Repositories.GestionAcademica.TiposTrabajosTitulacion.Implementations;
global using AGPTUG.Data.Repositories.GestionAcademica.TiposTrabajosTitulacion.Interfaces;
global using AGPTUG.Data.Repositories.GestionAcademica.Usuarios.Implementations;
global using AGPTUG.Data.Repositories.GestionAcademica.Usuarios.Interfaces;
global using AGPTUG.Data.Repositories.RevisionAcademica.Asignaciones.Implementations;
global using AGPTUG.Data.Repositories.RevisionAcademica.Asignaciones.Interfaces;
global using AGPTUG.Data.Repositories.RevisionAcademica.Revisiones.Implementations;
global using AGPTUG.Data.Repositories.RevisionAcademica.Revisiones.Interfaces;
global using AGPTUG.Data.Repositories.RevisionAcademica.Revisores.Implementations;
global using AGPTUG.Data.Repositories.RevisionAcademica.Revisores.Interfaces;
global using AGPTUG.Data.Repositories.RevisionAcademica.Seguimientos.Implementations;
global using AGPTUG.Data.Repositories.RevisionAcademica.Seguimientos.Interfaces;
global using AGPTUG.Data.Services.Persistence.Implementations;
global using AGPTUG.Data.Services.Persistence.Interfaces;

// AGPTUG - Models
global using AGPTUG.Models.Auth;
global using AGPTUG.Models.Dashboard.Academico;
global using AGPTUG.Models.Dashboard.Seguimiento;
global using AGPTUG.Models.GestionAcademica.CiclosAcademicos.Request;
global using AGPTUG.Models.GestionAcademica.CiclosAcademicos.Response;
global using AGPTUG.Models.GestionAcademica.Estudiantes.Request;
global using AGPTUG.Models.GestionAcademica.Estudiantes.Response;
global using AGPTUG.Models.GestionAcademica.Investigaciones.Request;
global using AGPTUG.Models.GestionAcademica.Investigaciones.Response;
global using AGPTUG.Models.GestionAcademica.Pilotos;
global using AGPTUG.Models.GestionAcademica.PerfilDocente.Request;
global using AGPTUG.Models.GestionAcademica.PerfilDocente.Response;

global using AGPTUG.Models.GestionAcademica.Propuestas.Request;
global using AGPTUG.Models.GestionAcademica.Propuestas.Response;
global using AGPTUG.Models.GestionAcademica.TiposTrabajosTitulacion.Request;
global using AGPTUG.Models.GestionAcademica.TiposTrabajosTitulacion.Response;
global using AGPTUG.Models.GestionAcademica.Usuarios.Request;
global using AGPTUG.Models.GestionAcademica.Usuarios.Response;
global using AGPTUG.Models.RevisionAcademica.Asignaciones.Request;
global using AGPTUG.Models.RevisionAcademica.Asignaciones.Response;
global using AGPTUG.Models.RevisionAcademica.Revisiones.Request;
global using AGPTUG.Models.RevisionAcademica.Revisiones.Response;
global using AGPTUG.Models.RevisionAcademica.Revisores;

// AGPTUG - Shared
global using AGPTUG.Shared.Enums;
global using AGPTUG.Shared.Exceptions;

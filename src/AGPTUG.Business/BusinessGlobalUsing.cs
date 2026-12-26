
// System
global using System.Globalization;
global using System.Runtime.CompilerServices;

// Microsoft
global using Microsoft.Extensions.DependencyInjection;

// AGPTUG - Business
global using AGPTUG.Business.Common.Exceptions;
global using AGPTUG.Business.Security;
global using AGPTUG.Business.Services.Dashboard.Implementations;
global using AGPTUG.Business.Services.Dashboard.Interfaces;

global using AGPTUG.Business.Services.GestionAcademica.Implementations;
global using AGPTUG.Business.Services.GestionAcademica.Interfaces;
global using AGPTUG.Business.Services.GestionInvestigacion.Implementations;
global using AGPTUG.Business.Services.GestionInvestigacion.Interfaces;
global using AGPTUG.Business.Services.GestionUsuarios.Implementations;
global using AGPTUG.Business.Services.GestionUsuarios.Interfaces;

global using AGPTUG.Business.Services.Herramientas.Implementations;
global using AGPTUG.Business.Services.Herramientas.Interfaces;

global using AGPTUG.Business.Validations.Auth;
global using AGPTUG.Business.Validations.GestionAcademica.CiclosAcademicos;
global using AGPTUG.Business.Validations.GestionAcademica.Estudiantes;
global using AGPTUG.Business.Validations.GestionInvestigacion;
global using AGPTUG.Business.Validations.GestionAcademica.Pilotos;
global using AGPTUG.Business.Validations.GestionAcademica.Propuestas;
global using AGPTUG.Business.Validations.GestionInvestigacion.TiposTrabajosTitulacion;
global using AGPTUG.Business.Validations.GestionUsuarios;

global using AGPTUG.Business.Validations.RevisionAcademica.Asignaciones;
global using AGPTUG.Business.Validations.RevisionAcademica.Revisiones;
global using AGPTUG.Business.Services.RevisionAcademica.Implementations;
global using AGPTUG.Business.Services.RevisionAcademica.Interfaces;

// AGPTUG - Data
global using AGPTUG.Data.PropuestasHistoricas.Interfaces;
global using AGPTUG.Data.Repositories.Auth.Interfaces;
global using AGPTUG.Data.Repositories.Dashboard.Interfaces;
global using AGPTUG.Data.Repositories.GestionAcademica.Interfaces;
global using AGPTUG.Data.Repositories.GestionInvestigacion.Interfaces;
global using AGPTUG.Data.Repositories.GestionUsuarios.Interfaces;
global using AGPTUG.Data.Repositories.RevisionAcademica.Interfaces;

// AGPTUG - Infrastructure
global using AGPTUG.Infrastructure.Similitud;

// AGPTUG - Models
global using AGPTUG.Models.Auth;
global using AGPTUG.Models.Common.Api;
global using AGPTUG.Models.Dashboard.Academico;
global using AGPTUG.Models.Dashboard.Seguimiento;
global using AGPTUG.Models.GestionAcademica.CiclosAcademicos.Request;
global using AGPTUG.Models.GestionAcademica.CiclosAcademicos.Response;
global using AGPTUG.Models.GestionAcademica.Estudiantes.Request;
global using AGPTUG.Models.GestionAcademica.Estudiantes.Response;
global using AGPTUG.Models.GestionInvestigacion.Investigaciones.Request;
global using AGPTUG.Models.GestionInvestigacion.Investigaciones.Response;
global using AGPTUG.Models.GestionInvestigacion.AreasConocimiento.Request;
global using AGPTUG.Models.GestionInvestigacion.AreasConocimiento.Response;
global using AGPTUG.Models.GestionAcademica.Pilotos;
global using AGPTUG.Models.GestionAcademica.Propuestas.Request;
global using AGPTUG.Models.GestionAcademica.Propuestas.Response;
global using AGPTUG.Models.GestionInvestigacion.TiposTrabajosTitulacion.Request;
global using AGPTUG.Models.GestionInvestigacion.TiposTrabajosTitulacion.Response;
global using AGPTUG.Models.GestionUsuarios.PerfilDocente.Request;
global using AGPTUG.Models.GestionUsuarios.PerfilDocente.Response;
global using AGPTUG.Models.GestionUsuarios.Usuarios.Request;
global using AGPTUG.Models.GestionUsuarios.Usuarios.Response;
global using AGPTUG.Models.GestionUsuarios.PerfilUsuario.Request;
global using AGPTUG.Models.GestionUsuarios.PerfilUsuario.Response;

global using AGPTUG.Models.RevisionAcademica.Asignaciones.Request;
global using AGPTUG.Models.RevisionAcademica.Asignaciones.Response;
global using AGPTUG.Models.RevisionAcademica.Revisiones.Request;
global using AGPTUG.Models.RevisionAcademica.Revisiones.Response;
global using AGPTUG.Models.RevisionAcademica.Revisores;

global using AGPTUG.Models.Herramientas.PropuestasHistoricas;
global using AGPTUG.Models.Herramientas.Similitud.Request;
global using AGPTUG.Models.Herramientas.Similitud.Response;


// AGPTUG - Shared
global using AGPTUG.Shared.Enums;
global using AGPTUG.Shared.Security;
global using AGPTUG.Shared.Exceptions;

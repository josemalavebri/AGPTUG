
// System
global using System.Globalization;
global using System.Runtime.CompilerServices;

// Microsoft
global using Microsoft.Extensions.DependencyInjection;

// AGPTUG - Business
global using AGPTUG.Business.Common.Exceptions;
global using AGPTUG.Business.Services.Auth.Implementations;
global using AGPTUG.Business.Services.Auth.Interfaces;
global using AGPTUG.Business.Services.Dashboard.Implementations;
global using AGPTUG.Business.Services.Dashboard.Interfaces;

global using AGPTUG.Business.Services.GestionAcademica.CiclosAcademicos.Implementations;
global using AGPTUG.Business.Services.GestionAcademica.CiclosAcademicos.Interfaces;
global using AGPTUG.Business.Services.GestionAcademica.Estudiantes.Implementations;
global using AGPTUG.Business.Services.GestionAcademica.Estudiantes.Interfaces;
global using AGPTUG.Business.Services.GestionAcademica.Investigaciones.Implementations;
global using AGPTUG.Business.Services.GestionAcademica.Investigaciones.Interfaces;
global using AGPTUG.Business.Services.GestionAcademica.Pilotos.Implementations;
global using AGPTUG.Business.Services.GestionAcademica.Pilotos.Interfaces;
global using AGPTUG.Business.Services.GestionAcademica.Propuestas.Implementations;
global using AGPTUG.Business.Services.GestionAcademica.Propuestas.Interfaces;
global using AGPTUG.Business.Services.GestionAcademica.TiposTrabajosTitulacion.Implementations;
global using AGPTUG.Business.Services.GestionAcademica.TiposTrabajosTitulacion.Interfaces;
global using AGPTUG.Business.Services.GestionAcademica.Usuarios.Implementations;
global using AGPTUG.Business.Services.GestionAcademica.Usuarios.Interfaces;

global using AGPTUG.Business.Services.Herramientas.PropuestasHistoricas.Implementations;
global using AGPTUG.Business.Services.Herramientas.PropuestasHistoricas.Interfaces;
global using AGPTUG.Business.Services.Herramientas.SimilitudPropuestas.Implementations;
global using AGPTUG.Business.Services.Herramientas.SimilitudPropuestas.Interfaces;

global using AGPTUG.Business.Validations.Auth;
global using AGPTUG.Business.Validations.GestionAcademica.CiclosAcademicos;
global using AGPTUG.Business.Validations.GestionAcademica.Estudiantes;
global using AGPTUG.Business.Validations.GestionAcademica.Investigaciones;
global using AGPTUG.Business.Validations.GestionAcademica.Pilotos;
global using AGPTUG.Business.Validations.GestionAcademica.Propuestas;
global using AGPTUG.Business.Validations.GestionAcademica.TiposTrabajosTitulacion;
global using AGPTUG.Business.Validations.GestionAcademica.Usuarios;

global using AGPTUG.Business.Validations.RevisionAcademica.Asignaciones;
global using AGPTUG.Business.Validations.RevisionAcademica.Revisiones;
global using AGPTUG.Business.Services.RevisionAcademica.Asignaciones.Implementations;
global using AGPTUG.Business.Services.RevisionAcademica.Asignaciones.Interfaces;
global using AGPTUG.Business.Services.RevisionAcademica.Revisiones.Implementations;
global using AGPTUG.Business.Services.RevisionAcademica.Revisiones.Interfaces;
global using AGPTUG.Business.Services.RevisionAcademica.Revisores.Implementations;
global using AGPTUG.Business.Services.RevisionAcademica.Revisores.Interfaces;
global using AGPTUG.Business.Services.RevisionAcademica.Seguimientos.Implementations;
global using AGPTUG.Business.Services.RevisionAcademica.Seguimientos.Interfaces;

// AGPTUG - Data
global using AGPTUG.Data.PropuestasHistoricas.Repositories.Interfaces;
global using AGPTUG.Data.Repositories.Auth.Interfaces;
global using AGPTUG.Data.Repositories.Dashboard.Interfaces;
global using AGPTUG.Data.Repositories.GestionAcademica.CiclosAcademicos.Interfaces;
global using AGPTUG.Data.Repositories.GestionAcademica.Estudiantes.Interfaces;
global using AGPTUG.Data.Repositories.GestionAcademica.Investigaciones.Interfaces;
global using AGPTUG.Data.Repositories.GestionAcademica.Pilotos.Interfaces;
global using AGPTUG.Data.Repositories.GestionAcademica.Propuestas.Interfaces;
global using AGPTUG.Data.Repositories.GestionAcademica.TiposTrabajosTitulacion.Interfaces;

global using AGPTUG.Data.Repositories.GestionAcademica.Usuarios.Interfaces;
global using AGPTUG.Data.Repositories.RevisionAcademica.Asignaciones.Interfaces;
global using AGPTUG.Data.Repositories.RevisionAcademica.Revisores.Interfaces;
global using AGPTUG.Data.Repositories.RevisionAcademica.Seguimientos.Interfaces;
global using AGPTUG.Data.Repositories.RevisionAcademica.Revisiones.Interfaces;
global using AGPTUG.Data.Repositories.GestionAcademica.PerfilDocente.Interfaces;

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
global using AGPTUG.Models.GestionAcademica.Investigaciones.Request;
global using AGPTUG.Models.GestionAcademica.Investigaciones.Response;
global using AGPTUG.Models.GestionAcademica.Pilotos;
global using AGPTUG.Models.GestionAcademica.Propuestas.Request;
global using AGPTUG.Models.GestionAcademica.Propuestas.Response;
global using AGPTUG.Models.GestionAcademica.TiposTrabajosTitulacion.Request;
global using AGPTUG.Models.GestionAcademica.TiposTrabajosTitulacion.Response;
global using AGPTUG.Models.GestionAcademica.PerfilDocente.Request;
global using AGPTUG.Models.GestionAcademica.PerfilDocente.Response;
global using AGPTUG.Models.GestionAcademica.Usuarios.Request;
global using AGPTUG.Models.GestionAcademica.Usuarios.Response;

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
global using AGPTUG.Shared.Exceptions;

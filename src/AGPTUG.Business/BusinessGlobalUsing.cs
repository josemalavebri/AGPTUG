// System
global using System.Globalization;
global using System.Runtime.CompilerServices;

// Microsoft
global using Microsoft.Extensions.DependencyInjection;

// AGPTUG - Business
global using AGPTUG.Business.Common.Exceptions;
global using AGPTUG.Business.Services.Academico.Implementations;
global using AGPTUG.Business.Services.Dashboard.Implementations;
global using AGPTUG.Business.Services.Estudiantes.Implementations;
global using AGPTUG.Business.Services.Investigacion.Implementations;
global using AGPTUG.Business.Services.Propuestas.Implementations;
global using AGPTUG.Business.Services.Revisiones.Implementations;
global using AGPTUG.Business.Services.Usuarios.Implementations;
global using AGPTUG.Business.Services.Academico.Interfaces;
global using AGPTUG.Business.Services.Dashboard.Interfaces;
global using AGPTUG.Business.Services.Estudiantes.Interfaces;
global using AGPTUG.Business.Services.Investigacion.Interfaces;
global using AGPTUG.Business.Services.Propuestas.Interfaces;
global using AGPTUG.Business.Services.Revisiones.Interfaces;
global using AGPTUG.Business.Services.Usuarios.Interfaces;
global using AGPTUG.Business.Validations;
global using AGPTUG.Business.Services.PropuestasSimilitudes.Implementations;
global using AGPTUG.Business.Services.PropuestasSimilitudes.Interfaces;

// AGPTUG - Data
global using AGPTUG.Data.Repositories.Academico.Interfaces;
global using AGPTUG.Data.Repositories.Dashboard.Interfaces;
global using AGPTUG.Data.Repositories.Estudiantes.Interfaces;
global using AGPTUG.Data.Repositories.Investigacion.Interfaces;
global using AGPTUG.Data.Repositories.Propuestas.Interfaces;
global using AGPTUG.Data.Repositories.Revisiones.Interfaces;
global using AGPTUG.Data.Repositories.Revisores.Interfaces;
global using AGPTUG.Data.Repositories.Usuarios.Interfaces;

// AGPTUG - Models
global using AGPTUG.Models.Revisiones.Asignaciones.Request;
global using AGPTUG.Models.Revisiones.Asignaciones.Response;
global using AGPTUG.Models.Usuarios.Auth;
global using AGPTUG.Models.Academico.Catalogos.TiposTrabajoTitulacion;
global using AGPTUG.Models.Academico.CiclosAcademicos;
global using AGPTUG.Models.Estudiantes.Request;
global using AGPTUG.Models.Estudiantes.Response;
global using AGPTUG.Models.Investigacion.Request;
global using AGPTUG.Models.Investigacion.Response;
global using AGPTUG.Models.Propuestas.Pilotos;
global using AGPTUG.Models.Propuestas.Request;
global using AGPTUG.Models.Propuestas.Response;
global using AGPTUG.Models.Query;
global using AGPTUG.Models.Revisiones.Revisiones.Request;
global using AGPTUG.Models.Revisiones.Revisiones.Response;
global using AGPTUG.Models.Usuarios.Usuarios;
global using AGPTUG.Models.Dashboard;
global using AGPTUG.Models.Revisiones.Revisores;
global using AGPTUG.Models.Dashboard.Academico;
global using AGPTUG.Models.Dashboard.Seguimiento;
global using AGPTUG.Models.Propuestas.Historicas;
global using AGPTUG.Data.Propuestas.Repositories.Interfaces;
global using AGPTUG.Models.Common;
global using AGPTUG.Models.PropuestasSimilitud.Request;
global using AGPTUG.Models.PropuestasSimilitud.Response;

// AGPTUG - Infrastructure
global using AGPTUG.Infrastructure.Similitud;

// AGPTUG - Shared
global using AGPTUG.Shared.Enums;
global using AGPTUG.Shared.Exceptions;


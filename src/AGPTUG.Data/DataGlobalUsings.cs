// System
global using System.Data.Common;
global using System.Linq.Expressions;

// Microsoft
global using Microsoft.AspNetCore.Identity;
global using Microsoft.EntityFrameworkCore;
global using Microsoft.EntityFrameworkCore.Metadata.Builders;
global using Microsoft.EntityFrameworkCore.Design;
global using Microsoft.Extensions.Configuration;
global using Microsoft.Extensions.DependencyInjection;
global using Microsoft.Extensions.Logging;

// AGPTUG - Data
global using AGPTUG.Data.Common.Const;
global using AGPTUG.Data.Common.Exceptions;
global using AGPTUG.Data.Repositories.Implementations;
global using AGPTUG.Data.Repositories.Interfaces;
global using AGPTUG.Data.Services.Interfaces;
global using AGPTUG.Data.Services.Implementations;
global using AGPTUG.Data.Persistence.Context;
global using AGPTUG.Data.Persistence.Entities.Academico;
global using AGPTUG.Data.Persistence.Entities.Estudiantes;
global using AGPTUG.Data.Persistence.Entities.Investigacion;
global using AGPTUG.Data.Persistence.Entities.Personas;
global using AGPTUG.Data.Persistence.Entities.Pilotos;
global using AGPTUG.Data.Persistence.Entities.Propuestas;
global using AGPTUG.Data.Persistence.Entities.Revisiones;
global using AGPTUG.Data.Persistence.Entities.Usuarios;
global using AGPTUG.Data.Persistence.Extension;

// AGPTUG - Models - Response
global using AGPTUG.Models.Revisores;
global using AGPTUG.Models.Asignaciones.Request;
global using AGPTUG.Models.Asignaciones.Response;
global using AGPTUG.Models.Auth.Response;
global using AGPTUG.Models.Catalogos.TiposTrabajoTitulacion.Request;
global using AGPTUG.Models.Catalogos.TiposTrabajoTitulacion.Response;
global using AGPTUG.Models.CiclosAcademicos.Request;
global using AGPTUG.Models.CiclosAcademicos.Response;
global using AGPTUG.Models.Estudiantes.Request;
global using AGPTUG.Models.Estudiantes.Response;
global using AGPTUG.Models.Investigacion.Request;
global using AGPTUG.Models.Investigacion.Response;
global using AGPTUG.Models.Pilotos.Request;
global using AGPTUG.Models.Pilotos.Response;
global using AGPTUG.Models.Propuestas.Request;
global using AGPTUG.Models.Propuestas.Response;
global using AGPTUG.Models.Query;
global using AGPTUG.Models.Query.DTOs;
global using AGPTUG.Models.Revisiones.Request;
global using AGPTUG.Models.Revisiones.Response;
global using AGPTUG.Models.Usuarios.Request;
global using AGPTUG.Models.Usuarios.Response;
global using AGPTUG.Models.Dashboard.Academico;
global using AGPTUG.Models.Dashboard.Seguimiento;


// AGPTUG - Shared
global using AGPTUG.Shared.Enums;
global using AGPTUG.Shared.Exceptions;

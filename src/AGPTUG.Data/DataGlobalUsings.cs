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

global using AGPTUG.Data.Repositories.Academico.Implementations;
global using AGPTUG.Data.Repositories.Dashboard.Implementations;
global using AGPTUG.Data.Repositories.Estudiantes.Implementations;
global using AGPTUG.Data.Repositories.Investigacion.Implementations;
global using AGPTUG.Data.Repositories.Propuestas.Implementations;
global using AGPTUG.Data.Repositories.Revisiones.Implementations;
global using AGPTUG.Data.Repositories.Revisores.Implementations;
global using AGPTUG.Data.Repositories.Usuarios.Implementations;
global using AGPTUG.Data.Repositories.Academico.Interfaces;
global using AGPTUG.Data.Repositories.Dashboard.Interfaces;
global using AGPTUG.Data.Repositories.Estudiantes.Interfaces;
global using AGPTUG.Data.Repositories.Investigacion.Interfaces;
global using AGPTUG.Data.Repositories.Propuestas.Interfaces;
global using AGPTUG.Data.Repositories.Revisiones.Interfaces;
global using AGPTUG.Data.Repositories.Revisores.Interfaces;
global using AGPTUG.Data.Repositories.Usuarios.Interfaces;

global using AGPTUG.Data.Services.Persistence.Interfaces;
global using AGPTUG.Data.Services.Persistence.Implementations;

global using AGPTUG.Data.Persistence.Context;
global using AGPTUG.Data.Persistence.Entities.Academico;
global using AGPTUG.Data.Persistence.Entities.Estudiantes;
global using AGPTUG.Data.Persistence.Entities.Investigacion;
global using AGPTUG.Data.Persistence.Entities.Usuarios;
global using AGPTUG.Data.Persistence.Entities.Propuestas;
global using AGPTUG.Data.Persistence.Entities.Revisiones;
global using AGPTUG.Data.Persistence.Extension;

// AGPTUG - Models 
global using AGPTUG.Models.Revisiones.Revisores;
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
global using AGPTUG.Models.Dashboard.Academico;
global using AGPTUG.Models.Dashboard.Seguimiento;

// AGPTUG - Shared
global using AGPTUG.Shared.Enums;
global using AGPTUG.Shared.Exceptions;

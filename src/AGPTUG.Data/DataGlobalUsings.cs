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
global using AGPTUG.Data.Persistence.Context;
global using AGPTUG.Data.Persistence.Entities;
global using AGPTUG.Data.Persistence.Extension;
global using AGPTUG.Data.Repositories.Implementations;
global using AGPTUG.Data.Repositories.Interfaces;
global using AGPTUG.Data.Services.Interfaces;
global using AGPTUG.Data.Services.Implementations;

// AGPTUG - Models - Response
global using AGPTUG.Models.Usuario.Request;
global using AGPTUG.Models.Usuario.Response;
global using AGPTUG.Models.Rol.Response;
global using AGPTUG.Models.Auth;
global using AGPTUG.Models.Estudiante.Response;
global using AGPTUG.Models.Estudiante.Request;
global using AGPTUG.Models.Propuesta.Request;
global using AGPTUG.Models.Propuesta.Response;
global using AGPTUG.Models.Linea.Response;
global using AGPTUG.Models.FaseRevision.Response;
global using AGPTUG.Models.FaseRevision.Request;
global using AGPTUG.Models.Revision.Response;
global using AGPTUG.Models.Revision.Request;
global using AGPTUG.Models.Fase.Response;
global using AGPTUG.Models.Asignacion.Response;
global using AGPTUG.Models.Asignacion.Request;


// AGPTUG - Shared
global using AGPTUG.Shared.Enums;
global using AGPTUG.Shared.Exceptions;

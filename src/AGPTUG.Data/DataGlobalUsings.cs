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

// AGPTUG - Shared
global using AGPTUG.Shared.Enums;
global using AGPTUG.Shared.Exceptions;

// AGPTUG - Models
global using AGPTUG.Models.Usuario.Request;
global using AGPTUG.Models.Usuario.Response;
global using AGPTUG.Models.Rol.Request;
global using AGPTUG.Models.Rol.Response;
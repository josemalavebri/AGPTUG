// System
global using System.Data.Common;

// Microsoft
global using Microsoft.AspNetCore.Identity;
global using Microsoft.EntityFrameworkCore;
global using Microsoft.EntityFrameworkCore.Metadata.Builders;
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

// AGPTUG - Shared
global using AGPTUG.Shared.Enums;
global using AGPTUG.Shared.Exceptions;

// AGPTUG - Persistence
global using AGPTUG.Persistence.Interfaces;
// System
global using System.Diagnostics;
global using System.Security.Claims;
global using System.Text.Json;
global using System.Text.Json.Serialization;

// FluentValidation
global using FluentValidation;

// Microsoft - ASP.NET Core
global using Microsoft.AspNetCore.Authentication;
global using Microsoft.AspNetCore.Authentication.Cookies;
global using Microsoft.AspNetCore.Authorization;
global using Microsoft.AspNetCore.Authorization.Policy;
global using Microsoft.AspNetCore.Diagnostics;
global using Microsoft.AspNetCore.Mvc;
global using Microsoft.AspNetCore.Mvc.Filters;

// AGPTUG - Web
global using AGPTUG.Web;
global using AGPTUG.Web.Common.Exceptions;
global using AGPTUG.Web.Controllers.Base;
global using AGPTUG.Web.Infrastructure.Filters;
global using AGPTUG.Web.Infrastructure.Validations;
global using AGPTUG.Web.Infrastructure.Middleware;
global using AGPTUG.Web.Infrastructure.Routes;
global using AGPTUG.Web.Mappers;
global using AGPTUG.Web.Models;
global using AGPTUG.Web.Models.Api;
global using AGPTUG.Web.Models.View;
global using AGPTUG.Web.Services.Auth;
global using AGPTUG.Web.Services.Layout;
global using AGPTUG.Web.Services.Log;
global using AGPTUG.Web.Services.Security;
global using AGPTUG.Web.Services.Context;

// AGPTUG - Business
global using AGPTUG.Business;
global using AGPTUG.Business.Services.Interfaces;

// AGPTUG - Data
global using AGPTUG.Data;

// AGPTUG - Models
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
global using AGPTUG.Shared.Constants;
global using AGPTUG.Shared.Enums;
global using AGPTUG.Shared.Exceptions;

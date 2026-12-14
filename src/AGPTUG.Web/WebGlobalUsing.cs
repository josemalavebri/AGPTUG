// System
global using System.Diagnostics;
global using System.Security.Claims;
global using System.Text.Json;
global using System.Text.Json.Serialization;
global using System.Collections.Concurrent;

// FluentValidation
global using FluentValidation;

// Microsoft - ASP.NET Core
global using Microsoft.AspNetCore.SignalR;
global using Microsoft.AspNetCore.Authentication;
global using Microsoft.AspNetCore.Authentication.Cookies;
global using Microsoft.AspNetCore.Authorization;
global using Microsoft.AspNetCore.Authorization.Policy;
global using Microsoft.AspNetCore.Diagnostics;
global using Microsoft.AspNetCore.Mvc;
global using Microsoft.AspNetCore.Mvc.Filters;

// AGPTUG - Web
global using AGPTUG.Web;
global using AGPTUG.Web.Mappers;
global using AGPTUG.Web.Common.Exceptions;
global using AGPTUG.Web.Controllers.Base;
global using AGPTUG.Web.Infrastructure.Filters;
global using AGPTUG.Web.Infrastructure.Middleware;
global using AGPTUG.Web.Infrastructure.Routes;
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
global using AGPTUG.Business.Services.Academico.Interfaces;
global using AGPTUG.Business.Services.Dashboard.Interfaces;
global using AGPTUG.Business.Services.Estudiantes.Interfaces;
global using AGPTUG.Business.Services.Investigacion.Interfaces;
global using AGPTUG.Business.Services.Propuestas.Interfaces;
global using AGPTUG.Business.Services.Revisiones.Interfaces;
global using AGPTUG.Business.Services.Usuarios.Interfaces;
global using AGPTUG.Business.Services.PropuestasSimilitudes.Interfaces;

// AGPTUG - Data
global using AGPTUG.Data;

// AGPTUG - Data Propuestas
global using AGPTUG.Data.Propuestas;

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

// AGPTUG - Shared
global using AGPTUG.Shared.Constants;
global using AGPTUG.Shared.Enums;
global using AGPTUG.Shared.Exceptions;


// System
global using System.Collections.Concurrent;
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
global using Microsoft.AspNetCore.SignalR;

// AGPTUG - Business
global using AGPTUG.Business;
global using AGPTUG.Business.Common.Exceptions;
global using AGPTUG.Business.Services.Dashboard.Interfaces;
global using AGPTUG.Business.Services.GestionAcademica.Interfaces;
global using AGPTUG.Business.Services.GestionInvestigacion.Interfaces;
global using AGPTUG.Business.Services.GestionUsuarios.Interfaces;
global using AGPTUG.Business.Services.Herramientas.Interfaces;
global using AGPTUG.Business.Services.RevisionAcademica.Interfaces;

// AGPTUG - Data
global using AGPTUG.Data;

// AGPTUG - Data Propuestas
global using AGPTUG.Data.PropuestasHistoricas;

// AGPTUG - Models
global using AGPTUG.Models.Auth;
global using AGPTUG.Models.GestionAcademica.CiclosAcademicos.Request;
global using AGPTUG.Models.GestionAcademica.Estudiantes.Request;
global using AGPTUG.Models.GestionInvestigacion.Investigaciones.Request;
global using AGPTUG.Models.GestionInvestigacion.AreasConocimiento.Request;
global using AGPTUG.Models.GestionAcademica.Pilotos;
global using AGPTUG.Models.GestionUsuarios.PerfilDocente.Request;
global using AGPTUG.Models.GestionAcademica.Propuestas.Request;
global using AGPTUG.Models.GestionInvestigacion.TiposTrabajosTitulacion.Request;
global using AGPTUG.Models.RevisionAcademica.Asignaciones.Request;
global using AGPTUG.Models.RevisionAcademica.Revisiones.Request;
global using AGPTUG.Models.GestionUsuarios.Usuarios.Request;
global using AGPTUG.Models.GestionUsuarios.PerfilUsuario.Request;

// AGPTUG - Shared
global using AGPTUG.Shared.Constants;
global using AGPTUG.Shared.Enums;
global using AGPTUG.Shared.Security;
global using AGPTUG.Shared.Exceptions;

// AGPTUG - Web
global using AGPTUG.Web;
global using AGPTUG.Web.Common.Exceptions;
global using AGPTUG.Web.Controllers.Base;
global using AGPTUG.Web.Infrastructure.Filters;
global using AGPTUG.Web.Infrastructure.Authorization;
global using AGPTUG.Web.Infrastructure.Middleware;
global using AGPTUG.Web.Infrastructure.Routes;
global using AGPTUG.Web.Common.Mapping;
global using AGPTUG.Web.Models;
global using AGPTUG.Web.Models.Api;
global using AGPTUG.Web.Models.View;
global using AGPTUG.Web.Services.Auth;
global using AGPTUG.Web.Services.Context;
global using AGPTUG.Web.Services.Layout;
global using AGPTUG.Web.Services.Log;
global using AGPTUG.Web.Services.Security;
global using AGPTUG.Web.Infrastructure.Hubs;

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
global using AGPTUG.Business.Services.GestionAcademica.CiclosAcademicos.Interfaces;
global using AGPTUG.Business.Services.GestionAcademica.TiposTrabajosTitulacion.Interfaces;
global using AGPTUG.Business.Services.Dashboard.Interfaces;
global using AGPTUG.Business.Services.GestionAcademica.Estudiantes.Interfaces;
global using AGPTUG.Business.Services.GestionAcademica.Investigaciones.Interfaces;
global using AGPTUG.Business.Services.GestionAcademica.Pilotos.Interfaces;
global using AGPTUG.Business.Services.GestionAcademica.Propuestas.Interfaces;
global using AGPTUG.Business.Services.Herramientas.PropuestasHistoricas.Interfaces;
global using AGPTUG.Business.Services.RevisionAcademica.Asignaciones.Interfaces;
global using AGPTUG.Business.Services.RevisionAcademica.Revisiones.Interfaces;
global using AGPTUG.Business.Services.RevisionAcademica.Revisores.Interfaces;
global using AGPTUG.Business.Services.RevisionAcademica.Seguimientos.Interfaces;
global using AGPTUG.Business.Services.Auth.Interfaces;
global using AGPTUG.Business.Services.GestionAcademica.Usuarios.Interfaces;
global using AGPTUG.Business.Services.Herramientas.SimilitudPropuestas.Interfaces;

// AGPTUG - Data
global using AGPTUG.Data;

// AGPTUG - Data Propuestas
global using AGPTUG.Data.PropuestasHistoricas;

// AGPTUG - Models
global using AGPTUG.Models.RevisionAcademica.Asignaciones.Request;
global using AGPTUG.Models.RevisionAcademica.Asignaciones.Response;
global using AGPTUG.Models.Auth;
global using AGPTUG.Models.GestionAcademica.TiposTrabajosTitulacion.Request;
global using AGPTUG.Models.GestionAcademica.TiposTrabajosTitulacion.Response;
global using AGPTUG.Models.GestionAcademica.CiclosAcademicos.Request;
global using AGPTUG.Models.GestionAcademica.CiclosAcademicos.Response;
global using AGPTUG.Models.GestionAcademica.Estudiantes.Request;
global using AGPTUG.Models.GestionAcademica.Estudiantes.Response;
global using AGPTUG.Models.GestionAcademica.Investigaciones.Request;
global using AGPTUG.Models.GestionAcademica.Investigaciones.Response;
global using AGPTUG.Models.GestionAcademica.Pilotos;
global using AGPTUG.Models.GestionAcademica.Propuestas.Request;
global using AGPTUG.Models.GestionAcademica.Propuestas.Response;
global using AGPTUG.Models.Common.Query;
global using AGPTUG.Models.RevisionAcademica.Revisiones.Request;
global using AGPTUG.Models.RevisionAcademica.Revisiones.Response;
global using AGPTUG.Models.GestionAcademica.Usuarios.Usuarios;

// AGPTUG - Shared
global using AGPTUG.Shared.Constants;
global using AGPTUG.Shared.Enums;
global using AGPTUG.Shared.Exceptions;

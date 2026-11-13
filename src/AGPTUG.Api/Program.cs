// PROGRAM API
using AGPTUG.Api;
using AGPTUG.Business;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApiServices(builder.Configuration);
builder.Services.AddBusiness();


var app = builder.Build();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();

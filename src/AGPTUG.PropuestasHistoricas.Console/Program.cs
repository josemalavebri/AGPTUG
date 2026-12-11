
using AGPTUG.Propuestas.Configurations;
using AGPTUG.Propuestas.Context;
using AGPTUG.Propuestas.Import;
using Microsoft.EntityFrameworkCore;

var options = new DbContextOptionsBuilder<PropuestasHistoricasDbContext>()
    .UseSqlServer(DatabaseConfiguration.ConnectionString).Options;

await using var context = new PropuestasHistoricasDbContext(options);

var importer = new PropuestasExcelImporter(context);

var totalImportadas = await importer.ImportAsync(
    @"C:\Users\josem\Programacion\Proyectos\AGPTUG - Aplicacion - Prototipo\AGPTUG\datasets\propuestas-historicas.xlsx");

    
Console.WriteLine($"Registros importados: {totalImportadas}");

using AGPTUG.Data.PropuestasHistoricas.Configurations;
using AGPTUG.Data.PropuestasHistoricas.Context;
using AGPTUG.Data.PropuestasHistoricas.Import;
using Microsoft.EntityFrameworkCore;

var options = new DbContextOptionsBuilder<PropuestasHistoricasDbContext>()
    .UseSqlServer(DatabaseConfiguration.ConnectionString).Options;

await using var context = new PropuestasHistoricasDbContext(options);

var importer = new PropuestasExcelImporter(context);

//NO ES PORTABLE
var totalImportadas = await importer.ImportAsync(
    @"C:\Users\josem\Programacion\Proyectos\AGPTUG - Aplicacion - Prototipo\AGPTUG\datasets\data-propuestas-historicas.xlsx");


Console.WriteLine($"Registros importados: {totalImportadas}");

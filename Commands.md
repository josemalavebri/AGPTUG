# Entity Framework Core (EF Core)

## Crear migración

```powershell
dotnet ef migrations add "NombreMigracion" `
    --project .\src\AGPTUG.Data\AGPTUG.Data.csproj `
    --startup-project .\src\AGPTUG.Data\AGPTUG.Data.csproj `
    --context AGPTUGDbContext
```

## Actualizar base de datos

```powershell
dotnet ef database update `
    --project .\src\AGPTUG.Data\AGPTUG.Data.csproj `
    --startup-project .\src\AGPTUG.Data\AGPTUG.Data.csproj `
    --context AGPTUGDbContext
```

## Eliminar base de datos

```powershell
dotnet ef database drop --force `
    --project .\src\AGPTUG.Data\AGPTUG.Data.csproj `
    --startup-project .\src\AGPTUG.Data\AGPTUG.Data.csproj `
    --context AGPTUGDbContext
```

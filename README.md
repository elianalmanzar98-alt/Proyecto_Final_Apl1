# Proyecto_Final_Apl1

## Estructura

- `RegistroInventario`: aplicación web Blazor y punto de entrada.
- `RegistroInventario.Data`: modelos, `AppDbContext` y migraciones de Entity Framework Core.
- `RegistroInventario.Services`: servicios de aplicación y reglas de negocio.
- `RegistroInventario.Shared`: contratos compartidos entre capas.
- `RegistroInventario.Tests`: pruebas automatizadas.

Las referencias siguen una dirección única: la aplicación web consume Servicios, Datos y Shared; Servicios consume Datos y Shared; Datos no depende de la interfaz web.

## Compilar y ejecutar

```powershell
dotnet build RegistroInventario.slnx
dotnet test RegistroInventario.slnx
dotnet run --project RegistroInventario/RegistroInventario.csproj
```

Para administrar migraciones, usa `RegistroInventario.Data` como proyecto y `RegistroInventario` como proyecto de inicio.
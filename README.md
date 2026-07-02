# Bookstore.Shared - Guía de Modificación y Distribución de Paquetes NuGet

Este proyecto contiene los contratos, eventos y DTOs compartidos por los microservicios de la solución (como `OrderCreatedEvent`). Se distribuye a los microservicios mediante un paquete NuGet local (`.nupkg`).

Si necesitas realizar modificaciones en este proyecto y propagar los cambios a los microservicios, sigue esta guía:

---

## Flujo de Trabajo para Modificaciones

### Paso 1: Realizar los cambios en el código
Edita las clases, records o añade nuevos archivos de código en la estructura de este proyecto (bajo el directorio `src/Shared/`).

### Paso 2: Incrementar la versión del paquete
Es muy importante cambiar el número de versión para evitar problemas con la caché de NuGet en tus microservicios y en los servidores de Render.

1. Abre el archivo [Shared.csproj](file:///c:/Users/miche/Desktop/Bookstore/Bookstore.Shared/src/Shared/Shared.csproj).
2. Incrementa el valor en la etiqueta `<Version>` (por ejemplo, cambia de `1.0.0` a `1.0.1` o `1.1.0`):
   ```xml
   <Version>1.0.1</Version>
   ```

### Paso 3: Compilar y empaquetar
Abre una terminal en la raíz de este repositorio y ejecuta el comando de empaquetado:

```bash
dotnet pack -c Release
```

Esto generará el archivo `.nupkg` actualizado en la ruta:
`src/Shared/bin/Release/Bookstore.Shared.[Version].nupkg`

### Paso 4: Publicar el nuevo paquete a GitHub Packages
Para que los microservicios puedan consumir la nueva versión tanto en desarrollo local como en los contenedores de Docker y en Render, debes subir el archivo `.nupkg` generado a GitHub Packages.

Puedes ejecutar el siguiente comando en PowerShell desde la raíz de la solución `Bookstore`:

```powershell
# Reemplaza 1.0.1 por la versión que hayas generado
$version = "1.0.1"

# Sube el paquete al feed de GitHub Packages
dotnet nuget push "Bookstore.Shared\src\Shared\bin\Release\Bookstore.Shared.$version.nupkg" --source "https://nuget.pkg.github.com/mhpm/index.json" --api-key "TU_GITHUB_PAT"
```

### Paso 5: Actualizar la referencia en los microservicios
Finalmente, ve a cada microservicio y actualiza la referencia de versión en sus archivos `.csproj` ([InventoryService.csproj](file:///c:/Users/miche/Desktop/Bookstore/Bookstore.InventoryService/src/InventoryService/InventoryService.csproj) y [OrderService.csproj](file:///c:/Users/miche/Desktop/Bookstore/Bookstore.OrderService/src/OrderService/OrderService.csproj)):

```xml
<PackageReference Include="Bookstore.Shared" Version="1.0.1" />
```

Compila, confirma los cambios con Git y súbelos a GitHub (`git push`) para que Render redespliegue automáticamente con la nueva versión del paquete compartido.

# Pasos Pendientes - Instalación de Entity Framework 6

## Estado Actual

? **Completado:**
- Todas las entidades creadas y compilando correctamente en `RestaurantReservationSystem.Domain`
- DbContext creado en `RestaurantReservationSystem.Infrastructure\Persistence\RestaurantDbContext.cs`
- Configuración Fluent API completa para todas las entidades
- Archivo `packages.config` creado con la referencia a EntityFramework 6.4.4
- Archivo `App.config` creado en el proyecto Infrastructure
- **Scripts de instalación automática creados** ?

? **Pendiente:**
- Instalar Entity Framework 6 en el proyecto Infrastructure
- Actualizar el archivo `.csproj` con las referencias necesarias

## ?? Opción AUTOMÁTICA (La más fácil)

He creado scripts que harán todo el trabajo por ti:

### Pasos:

1. **Cierra Visual Studio completamente**

2. **Ejecuta el archivo `Instalar-EF6.bat`** (doble clic)
   - Está en la raíz de tu solución
   - Este script hará TODO automáticamente:
     - Descargará NuGet.exe si no existe
     - Descargará Entity Framework 6.4.4
     - Actualizará el archivo .csproj
     - Agregará todas las referencias necesarias

3. **Vuelve a abrir Visual Studio**

4. **Limpia y reconstruye la solución:**
   - Build > Clean Solution
   - Build > Rebuild Solution

¡Listo! Todo debería funcionar. ??

---

## Opciones Manuales (si prefieres hacerlo tú)

### Opción 1: Usando Visual Studio (Recomendado)

1. **Cierra y vuelve a abrir la solución** en Visual Studio

2. En el **Explorador de Soluciones**, haz clic derecho sobre el proyecto `RestaurantReservationSystem.Infrastructure`

3. Selecciona **"Administrar paquetes NuGet..."**

4. En la pestaña **"Examinar"**, busca `EntityFramework`

5. Selecciona **EntityFramework 6.4.4** y haz clic en **"Instalar"**

6. Acepta las licencias cuando se te solicite

### Opción 2: Usando la Consola del Administrador de Paquetes

1. Abre Visual Studio

2. Ve a **Tools > NuGet Package Manager > Package Manager Console**

3. En el **Default project**, selecciona `RestaurantReservationSystem.Infrastructure`

4. Ejecuta el siguiente comando:
   ```powershell
   Install-Package EntityFramework -Version 6.4.4
   ```

### Opción 3: Edición Manual del .csproj (Avanzado)

Si prefieres editar manualmente, **cierra Visual Studio** completamente y sigue estos pasos:

1. Abre el archivo `RestaurantReservationSystem.Infrastructure\RestaurantReservationSystem.Infrastructure.csproj` en un editor de texto

2. Busca la sección `<ItemGroup>` que contiene `<Reference Include="System" />` y agrega estas líneas **después** de las referencias existentes:

```xml
<Reference Include="EntityFramework, Version=6.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089, processorArchitecture=MSIL">
  <HintPath>..\packages\EntityFramework.6.4.4\lib\net45\EntityFramework.dll</HintPath>
</Reference>
<Reference Include="EntityFramework.SqlServer, Version=6.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089, processorArchitecture=MSIL">
  <HintPath>..\packages\EntityFramework.6.4.4\lib\net45\EntityFramework.SqlServer.dll</HintPath>
</Reference>
<Reference Include="System.ComponentModel.DataAnnotations" />
```

3. Busca la sección `<ItemGroup>` que contiene `<Compile Include="Properties\AssemblyInfo.cs" />` y agrégale:

```xml
<Compile Include="Persistence\RestaurantDbContext.cs" />
```

4. Antes de la línea `<Import Project="$(MSBuildToolsPath)\Microsoft.CSharp.targets" />`, agrega:

```xml
<ItemGroup>
  <None Include="App.config" />
  <None Include="packages.config" />
</ItemGroup>
```

5. Guarda el archivo y vuelve a abrir Visual Studio

## Verificación

Una vez instalado Entity Framework 6, verifica que todo funciona:

1. **Limpia y Reconstruye la Solución:**
   - Build > Clean Solution
   - Build > Rebuild Solution

2. Todos los proyectos deberían compilar sin errores

3. En la Consola del Administrador de Paquetes, ejecuta:
   ```powershell
   Enable-Migrations -ProjectName RestaurantReservationSystem.Infrastructure
   ```

## ¿Por qué estos errores?

Los errores actuales se deben a que:
- El paquete NuGet `EntityFramework` no está instalado en el proyecto Infrastructure
- Las referencias a `System.Data.Entity.dll` no están en el archivo .csproj
- Visual Studio necesita descargar los archivos DLL de Entity Framework desde NuGet

Una vez que instales Entity Framework 6 usando cualquiera de las opciones anteriores, todos los errores desaparecerán automáticamente.

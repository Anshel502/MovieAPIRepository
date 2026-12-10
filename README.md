# MovieStoreApi — Web API en ASP.NET Core (.NET 9)

Proyecto creado **desde cero** en **ASP.NET Core (.NET 9)** para la gestión y venta de películas. Implementa arquitectura en capas (`Controller → Service → Repository`), Entity Framework Core con SQL Server, DTOs estrictos, FluentValidation en español, Inyección de Dependencias (`Singleton`, `Scoped`, `Transient` y `Keyed Services`), autenticación JWT, consumo de API externa con `HttpClient` y configuración de CORS.

---

## 1. Tema del Proyecto y Tablas de la Base de Datos

El sistema administra el catálogo y las ventas de una **Tienda de Películas** (formatos Blu-ray, 4K UHD, DVD y Digital). La base de datos (`MovieStoreDB`) está integrada por **5 tablas relacionadas entre sí**:

1. **`Genres`**: Catálogo de géneros cinematográficos (`GenreId`, `Name`, `Description`).
2. **`Directors`**: Catálogo de directores (`DirectorId`, `Name`, `Nationality`).
3. **`Movies`**: Catálogo de películas en venta (`MovieId`, `Title`, `ReleaseYear`, `Price`, `Stock`, `Format`, `GenreId`, `DirectorId`).
4. **`Customers`**: Clientes registrados (`CustomerId`, `FullName`, `Email`, `Phone`).
5. **`Sales`**: Registro de ventas realizadas (`SaleId`, `SaleDate`, `Quantity`, `UnitPrice`, `TotalAmount`, `CustomerTier`, `ReceiptCode`, `MovieId`, `CustomerId`).

### Diagrama Entidad-Relación

```text
+-------------------+         +-----------------------------------+         +-------------------+
|      Genres       |         |              Movies               |         |     Directors     |
+-------------------+         +-----------------------------------+         +-------------------+
| PK GenreId        |1       *| PK MovieId                        |*       1| PK DirectorId     |
|    Name           |--------<|    Title                          |>--------|    Name           |
|    Description    |         |    ReleaseYear                    |         |    Nationality    |
+-------------------+         |    Price                          |         +-------------------+
                              |    Stock                          |
                              |    Format                         |
                              | FK GenreId                        |
                              | FK DirectorId                     |
                              +-----------------------------------+
                                                | 1
                                                |
                                                v *
+-------------------+         +-----------------------------------+
|     Customers     |         |               Sales               |
+-------------------+         +-----------------------------------+
| PK CustomerId     |1       *| PK SaleId                         |
|    FullName       |--------<|    SaleDate                       |
|    Email          |         |    Quantity                       |
|    Phone          |         |    UnitPrice                      |
+-------------------+         |    TotalAmount                    |
                              |    CustomerTier                   |
                              |    ReceiptCode                    |
                              | FK MovieId                        |
                              | FK CustomerId                     |
                              +-----------------------------------+
```

---

## 2. Inyección de Dependencias (Singleton, Scoped, Transient y Keyed Services)

En `Program.cs` se utilizan los tres ciclos de vida de .NET:

* **Singleton (`AddSingleton`)**:
  * `IStoreAuditService` → `StoreAuditService`: Mantiene en memoria el contador global de ventas procesadas desde el arranque del servidor (`StartedAtUtc`), compartiendo la misma instancia en toda la aplicación.
* **Scoped (`AddScoped` y `AddKeyedScoped`)**:
  * `MovieStoreDbContext`, los 5 repositorios (`IRepository<T>`), los 5 servicios CRUD (`ICrudService<...>`) y `IAuthService` se registran como **Scoped** para compartir la misma conexión y unidad de trabajo durante cada petición HTTP.
  * **Keyed Services (`AddKeyedScoped`)**: `IPricingService` se registra con dos claves:
    * `"regular"` → `RegularPricingService` (precio normal).
    * `"vip"` → `VipPricingService` (15% de descuento).
    * Se inyectan usando `[FromKeyedServices("vip")]` y `[FromKeyedServices("regular")]` en `SalesController` y `SaleService`.
* **Transient (`AddTransient`)**:
  * `IReceiptCodeGenerator` → `ReceiptCodeGenerator`: Genera un folio único (`MOV-YYYYMMDD-XXXXXX`) por cada venta, creando una instancia nueva cada vez que se solicita.
  * Todos los validadores de **FluentValidation** (`AddValidatorsFromAssemblyContaining<Program>()`) se registran como **Transient**.

---

## 3. Instrucciones para Ejecutar el Proyecto

1. **Configurar SQL Server en `appsettings.json`**:
   Enciende tu contenedor `sqlserver` (`docker start sqlserver`) y actualiza `ConnectionStrings:DefaultConnection` con tu contraseña de `sa`.

2. **Crear y aplicar las migraciones desde la terminal**:
   ```bash
   dotnet tool install --global dotnet-ef
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

3. **Iniciar la API**:
   ```bash
   dotnet run
   ```
   Disponible en `http://localhost:5050`.

4. **Probar en Postman**:
   * Importa `Postman_Collection.json`.
   * Ejecuta **`0. Autenticación (JWT) → POST Login - Éxito (200 OK)`** (`admin` / `Admin123!`). El token se guarda automáticamente en `{{jwt_token}}`.

5. **Probar CORS**:
   * Abre `frontend-simulacion.html` con **Live Server** (`http://127.0.0.1:5500`).
   * **Antes de CORS:** comenta `app.UseCors("MovieStoreCorsPolicy");` en `Program.cs`, reinicia la API y haz clic en *Consultar Catálogo (GET)* para capturar el bloqueo en DevTools (`F12`).
   * **Después de CORS:** descomenta `app.UseCors("MovieStoreCorsPolicy");`, reinicia la API y repite la consulta para capturar el `200 OK` y el header `Access-Control-Allow-Origin`.
# ApiMoviesRepo
# MovieAPIRepository

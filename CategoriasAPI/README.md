# CategoriasAPI — Semana 9

## Ejecutar en Windows
1. Instalar el SDK de .NET 8 (https://dotnet.microsoft.com/download/dotnet/8.0).
2. Extraer el ZIP y abrir la carpeta CategoriasAPI en Visual Studio Code.
3. Ejecutar Iniciar.bat o usar la terminal:

```powershell
dotnet build
dotnet run --no-launch-profile --urls http://localhost:5080
```

Mantener la terminal abierta. La API responde en http://localhost:5080/api/categorias.
No requiere base de datos ni paquetes NuGet externos. Los datos se reinician al detener la aplicación.

## Postman
Importar Postman/CategoriasAPI.postman_collection.json. Ejecutar las solicitudes en orden (o usar Run collection). La colección guarda automáticamente el ID creado para PUT y DELETE. Los tests comprueban los códigos HTTP y algunos datos de respuesta.

| Método | Ruta | Éxito |
|---|---|---|
| GET | /api/categorias | 200 |
| GET | /api/categorias/{id} | 200 |
| POST | /api/categorias | 201 |
| PUT | /api/categorias/{id} | 200 |
| DELETE | /api/categorias/{id} | 204 |

Nombre vacío: 400. Recurso inexistente: 404. El ID se asigna en el servidor. El servicio Singleton conserva la lista durante la ejecución; utiliza bloqueo y copias para evitar modificaciones concurrentes de la lista.

## Evidencias para entregar
Capturar Models/Categoria.cs, Services/CategoriaService.cs (todos los métodos), Controllers/CategoriasController.cs (todos los endpoints), Program.cs (registro Singleton) y los resultados reales de Postman. El informe PDF debe incluir portada, introducción, evidencias, explicación y conclusión. La tarea exige entregar únicamente el PDF; este ZIP es el proyecto de trabajo.

Nota: código fuente preparado para .NET 8, no compilado ni probado en el entorno de generación por ausencia del SDK. Las pruebas de Postman deben ejecutarse localmente.

## Interfaz visual
Abre http://localhost:5080/ para gestionar las categorías. La API y la colección Postman mantienen sus rutas originales.

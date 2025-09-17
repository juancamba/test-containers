Nota que la clase programa tiene esto al final de la clase public partial class Program { }



# Test de integracion 
SE puede hacer al service lo que estarías probando la integración con base de datos

Se puede hacer al controller, lo que estaría probando toda la integración simulando lo que realmente hace el usuario.


## TEst de integración postgres

Usamos los paquetes:

```
"Testcontainers.PostgreSql" Version="4.7.0"
"Npgsql.EntityFrameworkCore.PostgreSQL" Version="7.0.4"

```

# Test de integración Azurite Test Containers
Usamos los paquetes
```
"Azure.Storage.Blobs" Version="12.25.0" 
"Testcontainers.Azurite" Version="4.7.0"
```



# Test de integración controllers
Para esta rpueba solo estoy probando el controller, los services y la base de datos. Dejé afuera azurite

Paquetes:
```
"Microsoft.AspNetCore.Mvc.Testing" Version="6.0.0"
"Testcontainers.PostgreSql" Version="4.7.0"
"Npgsql.EntityFrameworkCore.PostgreSQL" Version="7.0.4"
```
El patrón con WebApplicationFactory<T> aparece mucho cuando los tests de integración no quieren probar solo el servicio/repositorio, sino que quieren levantar toda la API y probarla como si fueras un cliente real (usando HttpClient).




## Test con WebApplicationFactory

Levanta un servidor ASP.NET Core completo en memoria.

Arranca toda la aplicación (middlewares, controladores, DI, logging, etc).

Reemplaza las dependencias reales (como la DB) por una DB de Testcontainers.

Te da un HttpClient con el que llamas a la API como si fueras un cliente externo.

Es un test de integración end-to-end de la API.

Cambia bastante desde la versión de .Net 6 a la .Net 8. En este caso nos centramos en la versión de .Net 6 que hay poca documentación.
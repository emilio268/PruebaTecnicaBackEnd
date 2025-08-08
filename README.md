Prueba Técnica - Godoy Córdoba
Este proyecto es una aplicación web que consume datos de dos APIs públicas (Cat Facts y Giphy) y los muestra en una interfaz limpia. Además, gestiona un historial de búsquedas a través de un backend propio.

Tecnologías Utilizadas
Backend: .NET 9.0 (ASP.NET Core Web API)

Frontend: React

Base de Datos: SQL Server (local)

Autenticación: JSON Web Tokens (JWT)

Estilos: CSS puro

Gestión de Dependencias: NuGet (para .NET) y npm/Yarn (para React)

Características
Backend API
GET /api/fact: Obtiene un dato aleatorio de la API Cat Facts.

GET /api/gif?query=...: Busca un GIF en la API Giphy usando las primeras tres palabras del dato de gato.

GET /api/history: Muestra el historial de búsquedas (incluye dato completo, palabras clave, URL del GIF, y fecha).

Autenticación JWT
Todos los endpoints de la API (excepto el de token) requieren un token JWT válido.

Persistencia de Datos
Almacena el historial de búsquedas en la base de datos.

Frontend (React)
Pestaña "Resultado Actual": Muestra el GIF a la izquierda y el dato de gato a la derecha.

Pestaña "Historial": Muestra una tabla con la fecha, dato completo, palabras clave y URL del GIF.

Consumo de Token
El frontend obtiene un token JWT al cargar la página y lo usa en las llamadas a la API protegida.

Requisitos Previos
.NET SDK 8.0 o superior

Node.js (LTS, versiones 18.x o 20.x)

npm (versión 11.5.2)

Configuración e Instalación
Backend
Clonar el Repositorio:

bash
Copiar
Editar
git clone https://github.com/emilio268/PruebaTecnicaBackEnd
cd PruebaTecnicaGodoy/PruebaTecnica
Instalar Paquetes NuGet:

bash
Copiar
Editar
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer
dotnet add package System.IdentityModel.Tokens.Jwt
dotnet add package Microsoft.Extensions.Configuration.Binder
dotnet tool install --global dotnet-ef
Configurar Base de Datos y API Keys:

Edita el archivo appsettings.json:

json
Copiar
Editar
{
"ConnectionStrings": {
"DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=PruebaTecnica;Trusted_Connection=True;MultipleActiveResultSets=true"
},
"Jwt": {
"Key": "SecretKeyPruebaTecnicaGodoyCordoba08082025",
"Issuer": "localhost",
"Audience": "PruebaTecnica"
},
"Giphy": {
"ApiKey": "voaNIOg1u7ONPbckzWK71C48YqCOkhVP"
}
}
Aplicar Migraciones:

bash
Copiar
Editar
dotnet ef migrations add InitialCreate
dotnet ef database update
Ejecutar el Backend:

bash
Copiar
Editar
dotnet run
El backend estará disponible en:

http://localhost:5281

https://localhost:7160

Frontend
Clonar el Repositorio:

bash
Copiar
Editar
git clone https://github.com/emilio268/PruebaTecnicaFront
cd prueba-tecnica-godoy-front
Instalar Dependencias:

bash
Copiar
Editar
npm install
Configurar Variables de Entorno:

Crea un archivo .env con las variables necesarias.

Ejecutar el Frontend:

bash
Copiar
Editar
npm run dev # Usando Vite
npm start # Usando React
El frontend estará disponible en:

http://localhost:5173

http://localhost:3000

Principios de Diseño
Principios SOLID: Implementación de SRP (Responsabilidad Única) y DIP (Inversión de Dependencias).

Modularización: Código dividido en componentes y servicios.

Manejo de Errores: Lógica básica para manejar errores y estados de carga.

Variables de Entorno: Gestión de datos sensibles fuera del código fuente.

Autenticación JWT: Seguridad en la API.

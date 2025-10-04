<!-- Use this file to provide workspace-specific custom instructions to Copilot. For more details, visit https://code.visualstudio.com/docs/copilot/copilot-customization#_use-a-githubcopilotinstructionsmd-file -->
- [x] Verify that the copilot-instructions.md file in the .github directory is created. ✅ COMPLETED

- [x] Clarify Project Requirements ✅ COMPLETED
	<!-- Proyecto CRUD de estudiantes con .NET Core Web API, MySQL, Entity Framework Core, Docker -->

- [x] Scaffold the Project ✅ COMPLETED
	<!--
	Proyecto .NET Core Web API creado manualmente con:
	- StudentCRUD.csproj con dependencias
	- Program.cs configurado con Entity Framework y MySQL
	- Modelo Student con validaciones
	- ApplicationDbContext con datos de prueba
	- DTOs para operaciones CRUD
	- StudentsController con endpoints REST completos
	- Configuración Docker (Dockerfile, docker-compose.yml)
	- Scripts de inicialización MySQL
	- README.md completo con documentación
	-->

- [x] Customize the Project ✅ COMPLETED
	<!--
	Proyecto personalizado con:
	- CRUD completo de estudiantes con validaciones
	- Entity Framework Core con MySQL
	- Docker y docker-compose para contenedorización
	- Swagger para documentación API
	- Sistema de logging y manejo de errores
	- Endpoint de búsqueda
	- Datos de prueba iniciales
	- Configuración CORS para desarrollo
	-->

- [x] Install Required Extensions ✅ COMPLETED
	<!-- No se requieren extensiones específicas para este proyecto -->

- [x] Compile the Project ✅ COMPLETED
	<!--
	Proyecto compilado exitosamente:
	- Imagen Docker construida correctamente
	- Contenedores ejecutándose: API (puerto 5001), MySQL (puerto 3306), phpMyAdmin (puerto 8080)
	- API funcionando y respondiendo correctamente
	- Base de datos inicializada con datos de prueba
	- Agregado .gitignore completo para .NET Core
	-->

- [x] Create and Run Task ✅ COMPLETED
	<!--
	No se requieren tareas específicas de VS Code para este proyecto Docker.
	El proyecto se ejecuta completamente con docker compose up.
	-->

- [ ] Launch the Project
	<!--
	Verify that all previous steps have been completed.
	Prompt user for debug mode, launch only if confirmed.
	 -->

- [ ] Ensure Documentation is Complete
	<!--
	Verify that all previous steps have been completed.
	Verify that README.md and the copilot-instructions.md file in the .github directory exists and contains current project information.
	Clean up the copilot-instructions.md file in the .github directory by removing all HTML comments.
	 -->
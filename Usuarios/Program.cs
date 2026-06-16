
using espacioServicioUsuario;
using usuario;

List<Usuario>? tareas = await  UsuarioServicio.ObtenerUsuarios();

int cantidad = 5;
UsuarioServicio.mostrarUsuarios(cantidad,tareas);
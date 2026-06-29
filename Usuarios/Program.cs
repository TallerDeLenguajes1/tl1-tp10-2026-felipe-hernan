
/// <summary>
/// Punto de entrada de la aplicación.
/// Obtiene una lista de usuarios desde un servicio web y muestra
/// una cantidad determinada de ellos en la consola.
/// </summary>
using espacioServicioUsuario;
using usuario;

// Obtiene la lista de usuarios desde el servicio web.
List<Usuario>? usuarios = await UsuarioServicio.ObtenerUsuarios();

// Cantidad de usuarios que se desea mostrar.
int cantidad = 5;

// Muestra la cantidad de usuarios especificada.
UsuarioServicio.mostrarUsuarios(cantidad, usuarios);
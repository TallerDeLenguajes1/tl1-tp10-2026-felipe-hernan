/// <summary>
/// Punto de entrada de la aplicación.
/// Obtiene una lista de universidades desde un servicio web, las muestra en consola
/// y luego las guarda en un archivo JSON.
/// </summary>
using espacioServicioUniversidad;
using espacioUniversidad;

/// <summary>
/// Obtiene la lista de universidades desde el servicio.
/// </summary>
List<Universidad>? universidades = await  UniversidadServicio.ObtenerUniversidad();

/// <summary>
/// Muestra la información de las universidades en consola.
/// </summary>
UniversidadServicio.mostrarUniversidades(universidades);

/// <summary>
/// Guarda la lista de universidades en un archivo JSON.
/// </summary>
UniversidadServicio.GuardaJSON(universidades);
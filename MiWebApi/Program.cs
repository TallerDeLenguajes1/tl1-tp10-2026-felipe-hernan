
using espacioServicioUniversidad;
using espacioUniversidad;

List<Universidad>? universidades = await  UniversidadServicio.ObtenerUniversidad();

UniversidadServicio.mostrarUniversidades(universidades);
UniversidadServicio.GuardaJSON(universidades);
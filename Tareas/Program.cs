/// <summary>
/// Punto de entrada de la aplicación.
/// Obtiene una lista de tareas desde un servicio web, muestra las tareas
/// según su estado (pendientes y completas) y guarda la información
/// en un archivo JSON.
/// </summary>
using espacioServicio;
using espacioTarea;

/// <summary>
/// Obtiene la lista de tareas desde el servicio.
/// </summary>
List<Tarea>? tareas = await  TareaServicio.ObtenerTareas();

/// <summary>
/// Filtra y muestra las tareas pendientes.
/// </summary>
string estado = "pendiente";
TareaServicio.filtroEstadoTarea(estado,tareas);
/// <summary>
/// Filtra y muestra las tareas completadas.
/// </summary>
estado = "completo";
TareaServicio.filtroEstadoTarea(estado,tareas);
/// <summary>
/// Guarda la lista completa de tareas en un archivo JSON.
/// </summary>
TareaServicio.GuardaJSON(tareas);
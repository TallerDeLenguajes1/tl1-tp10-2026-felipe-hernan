using espacioServicio;
using espacioTarea;

List<Tarea>? tareas = await  TareaServicio.ObtenerTareas();

string estado = "pendiente";
TareaServicio.filtroEstadoTarea(estado,tareas);
estado = "completo";
TareaServicio.filtroEstadoTarea(estado,tareas);
TareaServicio.GuardaJSON(tareas);
using espacioTarea;
namespace espacioServicio;
using System.Text.Json;
// Clase encargada de obtener, guardar y mostrar tareas.
public static class TareaServicio
{
    // Cliente HTTP utilizado para realizar solicitudes a la API.
    private static readonly HttpClient client = new HttpClient();

    // Obtiene una lista de tareas desde la API JSONPlaceholder.
    public static async Task<List<Tarea>?> ObtenerTareas()
    {
        // Dirección de la API.
        var url = "https://jsonplaceholder.typicode.com/todos/";

        // Realiza la petición GET.
        HttpResponseMessage response = await client.GetAsync(url);

        // Verifica que la respuesta sea exitosa.
        response.EnsureSuccessStatusCode();

        // Lee el contenido de la respuesta.
        string responseBody = await response.Content.ReadAsStringAsync();

        // Convierte el JSON recibido en una lista de tareas.
        List<Tarea>? tareas = JsonSerializer.Deserialize<List<Tarea>>(responseBody);

        // Devuelve la lista obtenida.
        return tareas;
    }

    // Guarda una lista de tareas en un archivo JSON.
    public static void GuardaJSON(List<Tarea> tareas)
    {
        // Convierte la lista de tareas a formato JSON.
        string jsonString = JsonSerializer.Serialize(tareas);

        // Escribe el JSON en el archivo tareas.json.
        File.WriteAllText("tareas.json", jsonString);
    }

    // Muestra por consola las tareas según el estado solicitado.
    public static void filtroEstadoTarea(string estado, List<Tarea> tareas)
    {
        // Recorre todas las tareas de la lista.
        foreach (var item in tareas)
        {
            // Si se solicita mostrar tareas completas.
            if (estado == "completo" && item.Completed)
            {
                Console.WriteLine($"Titulo {item.Title} Estado: Completado");
            }
            // Si se solicita mostrar tareas pendientes.
            else if (estado == "pendiente" && !item.Completed)
            {
                Console.WriteLine($"Titulo {item.Title} Estado: Pendiente");
            }
        }
    }
}
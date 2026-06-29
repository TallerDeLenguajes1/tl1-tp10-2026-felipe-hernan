using espacioUniversidad;
namespace espacioServicioUniversidad;
using System.Text.Json;
// Clase encargada de obtener, guardar y mostrar tareas.
public static class UniversidadServicio
{
    // Cliente HTTP utilizado para realizar solicitudes a la API.
    private static readonly HttpClient client = new HttpClient();

    // Obtiene una lista de tareas desde la API JSONPlaceholder.
    public static async Task<List<Universidad>?> ObtenerUniversidad()
    {
        // Dirección de la API.
        var url = "http://universities.hipolabs.com/search?country=Argentina";

        // Realiza la petición GET.
        HttpResponseMessage response = await client.GetAsync(url);

        // Verifica que la respuesta sea exitosa.
        response.EnsureSuccessStatusCode();

        // Lee el contenido de la respuesta.
        string responseBody = await response.Content.ReadAsStringAsync();

        // Convierte el JSON recibido en una lista de tareas.
        List<Universidad>? universidades = JsonSerializer.Deserialize<List<Universidad>>(responseBody);

        // Devuelve la lista obtenida.
        return universidades;
    }


    // Muestra por consola las universidades según el estado solicitado.
    public static void mostrarUniversidades(List<Universidad> universidad)
    {
        foreach (var item in universidad)
        {
            Console.WriteLine($"\nNombre: {item.name} ");
            Console.WriteLine($"Pais: {item.country}");
            Console.WriteLine($"Provicia : {item.stateprovince}");
            Console.WriteLine($"Dominio : {item.domains[0]}"); 
            Console.WriteLine($"Pagina web  : {item.web_pages[0]}");
        }
    }
    // Guarda una lista de universidades en un archivo JSON.
    public static void GuardaJSON(List<Universidad> universidades)
    {
        // Convierte la lista de tareas a formato JSON.
        string jsonString = JsonSerializer.Serialize(universidades);

        // Escribe el JSON en el archivo universidades.json.
        File.WriteAllText("universidades.json", jsonString);
    }
}
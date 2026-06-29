using usuario;
namespace espacioServicioUsuario;
using System.Text.Json;
// Clase encargada de obtener, guardar y mostrar tareas.
public static class UsuarioServicio
{
    // Cliente HTTP utilizado para realizar solicitudes a la API.
    private static readonly HttpClient client = new HttpClient();

    // Obtiene una lista de tareas desde la API JSONPlaceholder.
    public static async Task<List<Usuario>?> ObtenerUsuarios()
    {
        // Dirección de la API.
        var url = "https://jsonplaceholder.typicode.com/users/";

        // Realiza la petición GET.
        HttpResponseMessage response = await client.GetAsync(url);

        // Verifica que la respuesta sea exitosa.
        response.EnsureSuccessStatusCode();

        // Lee el contenido de la respuesta.
        string responseBody = await response.Content.ReadAsStringAsync();

        // Convierte el JSON recibido en una lista de tareas.
        List<Usuario>? usuarios = JsonSerializer.Deserialize<List<Usuario>>(responseBody);

        // Devuelve la lista obtenida.
        return usuarios;
    }


    // Muestra por consola las tareas según el estado solicitado.
    public static void mostrarUsuarios(int cantidad,List<Usuario> usuarios)
    {

        for (int i = 0; i < cantidad; i++)
        {
            Console.WriteLine($"\nNombre: {usuarios[i].username} ");
            Console.WriteLine($"Correo: {usuarios[i].email}");
            Console.WriteLine($"Domicilio:");
            Console.WriteLine($"    Ciudad: {usuarios[i].address.city}");
            Console.WriteLine($"    Calle: {usuarios[i].address.street}");
            Console.WriteLine($"    Codigo postal: {usuarios[i].address.zipcode}");
            Console.WriteLine($"    Suite: {usuarios[i].address.suite}");
            Console.WriteLine($"    Coordenadas: latitud {usuarios[i].address.geo.lat} longitud {usuarios[i].address.geo.lng}");
            
        }   
    }
}
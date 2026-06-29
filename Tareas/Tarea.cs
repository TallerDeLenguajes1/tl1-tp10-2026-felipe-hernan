using System.Text.Json.Serialization;
/// <summary>
/// Espacio de nombres que contiene la definición de la clase <see cref="Tarea"/>.
/// </summary>
namespace espacioTarea;


/// <summary>
/// Representa una tarea obtenida desde un servicio web en formato JSON.
/// Contiene información sobre el usuario propietario de la tarea, su identificador,
/// el título y si ha sido completada.
/// </summary>
public class Tarea
{
    
    private int userID;
    private int id;
    private string? title;
    private bool completed;


    /// <summary>
    /// Constructor de la clase <see cref="Tarea"/>.
    /// Este constructor es necesario para permitir la deserialización del objeto desde JSON.
    /// </summary>
    //necesario si se tiene un constructor con carga de atributos
    public Tarea()
    {
    }

/// <summary>
    /// Obtiene o establece el identificador del usuario al que pertenece la tarea.
    /// Se corresponde con la propiedad <c>userID</c> del objeto JSON.
    /// </summary>
    /// <value>
    /// Identificador del usuario propietario de la tarea.
    /// </value>
    //necesario para que tome el json
    [JsonPropertyName("userId")]
    public int UserID { get => userID; set => userID = value; }

    /// <summary>
    /// Obtiene o establece el identificador único de la tarea.
    /// Se corresponde con la propiedad <c>id</c> del objeto JSON.
    /// </summary>
    /// <value>
    /// Identificador único de la tarea.
    /// </value>
    [JsonPropertyName("id")]
    public int Id { get => id; set => id = value; }

    /// <summary>
    /// Obtiene o establece el título o descripción breve de la tarea.
    /// Se corresponde con la propiedad <c>title</c> del objeto JSON.
    /// </summary>
    /// <value>
    /// Título de la tarea.
    /// </value>
    [JsonPropertyName("title")]
    public string? Title { get => title; set => title = value; }

    /// <summary>
    /// Obtiene o establece un valor que indica si la tarea ha sido completada.
    /// Se corresponde con la propiedad <c>completed</c> del objeto JSON.
    /// </summary>
    /// <value>
    /// <see langword="true"/> si la tarea está completada; en caso contrario, <see langword="false"/>.
    /// </value>
    [JsonPropertyName("completed")]
    public bool Completed { get => completed; set => completed = value; }
}
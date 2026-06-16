using System.Text.Json.Serialization;

namespace espacioTarea;
public class Tarea
{
    private int userID;
    private int id;
    private string title;
    private bool completed;

    //necesario si se tiene un constructor con carga de atributos
    public Tarea()
    {
    }

    //necesario para que tome el json
    [JsonPropertyName("userID")]
    public int UserID { get => userID; set => userID = value; }
    [JsonPropertyName("id")]
    public int Id { get => id; set => id = value; }
    [JsonPropertyName("title")]
    public string Title { get => title; set => title = value; }
    [JsonPropertyName("completed")]
    public bool Completed { get => completed; set => completed = value; }
}
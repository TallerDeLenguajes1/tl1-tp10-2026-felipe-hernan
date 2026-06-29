/// <summary>
/// Espacio de nombres que contiene la definición de la clase <see cref="Universidad"/>.
/// </summary>
namespace espacioUniversidad;

using System.Text.Json.Serialization;

/// <summary>
/// Representa la información de una universidad obtenida desde un servicio web en formato JSON.
/// Incluye datos como el nombre, país, provincia o estado, dominios y páginas web oficiales.
/// </summary>
public class Universidad
{

    /// <summary>
    /// Obtiene o establece la provincia o estado donde se encuentra la universidad.
    /// </summary>
    [JsonPropertyName("state-province")]
    public string stateprovince { get; set; }


    /// <summary>
    /// Obtiene o establece la lista de dominios asociados a la universidad.
    /// </summary>
    [JsonPropertyName("domains")]
    public List<string> domains { get; set; }

    /// <summary>
    /// Obtiene o establece el código del país según la norma ISO 3166-1 alfa-2.
    /// </summary>
    [JsonPropertyName("alpha_two_code")]
    public string alpha_two_code { get; set; }


    /// <summary>
    /// Obtiene o establece la lista de páginas web oficiales de la universidad.
    /// </summary>
    [JsonPropertyName("web_pages")]
    public List<string> web_pages { get; set; }

    /// <summary>
    /// Obtiene o establece el país donde se encuentra la universidad.
    /// </summary>
    [JsonPropertyName("country")]
    public string country { get; set; }

    /// <summary>
    /// Obtiene o establece el nombre de la universidad.
    /// </summary>
    [JsonPropertyName("name")]
    public string name { get; set; }
}


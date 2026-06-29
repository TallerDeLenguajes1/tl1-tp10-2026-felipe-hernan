
// Root myDeserializedClass = JsonSerializer.Deserialize<List<Root>>(myJsonResponse);

/// <summary>
/// Espacio de nombres que contiene las clases necesarias para representar
/// la información de un usuario obtenida desde un servicio web en formato JSON.
/// </summary>
namespace usuario;

using System.Text.Json.Serialization;

/// <summary>
/// Representa la dirección asociada a un usuario.
/// Incluye la calle, suite, ciudad, código postal y coordenadas geográficas.
/// </summary>
public class Address
{

    /// <summary>
    /// Obtiene o establece el nombre de la calle.
    /// </summary>
    [JsonPropertyName("street")]
    public string street { get; set; }

    /// <summary>
    /// Obtiene o establece la información adicional de la dirección
    /// (por ejemplo, número de departamento o suite).
    /// </summary>
    [JsonPropertyName("suite")]
    public string suite { get; set; }


    /// <summary>
    /// Obtiene o establece la ciudad de residencia del usuario.
    /// </summary>
    [JsonPropertyName("city")]
    public string city { get; set; }


    /// <summary>
    /// Obtiene o establece el código postal.
    /// </summary>
    [JsonPropertyName("zipcode")]
    public string zipcode { get; set; }


    /// <summary>
    /// Obtiene o establece las coordenadas geográficas de la dirección.
    /// </summary>
    [JsonPropertyName("geo")]
    public Geo geo { get; set; }
}

/// <summary>
/// Representa la información de la empresa a la que pertenece el usuario.
/// </summary>
public class Company
{

    /// <summary>
    /// Obtiene o establece el nombre de la empresa.
    /// </summary>
    [JsonPropertyName("name")]
    public string name { get; set; }

    /// <summary>
    /// Obtiene o establece el eslogan o frase representativa de la empresa.
    /// </summary>
    [JsonPropertyName("catchPhrase")]
    public string catchPhrase { get; set; }

    /// <summary>
    /// Obtiene o establece la descripción del rubro o actividad de la empresa.
    /// </summary>
    [JsonPropertyName("bs")]
    public string bs { get; set; }
}

/// <summary>
/// Representa las coordenadas geográficas de una ubicación.
/// </summary>
public class Geo
{
    /// <summary>
    /// Obtiene o establece la latitud.
    /// </summary>
    [JsonPropertyName("lat")]
    public string lat { get; set; }

    /// <summary>
    /// Obtiene o establece la longitud.
    /// </summary>
    [JsonPropertyName("lng")]
    public string lng { get; set; }
}

/// <summary>
/// Representa la información de un usuario obtenida desde un servicio web.
/// Contiene datos personales, dirección, empresa y medios de contacto.
/// </summary>
public class Usuario
{

    /// <summary>
    /// Inicializa una nueva instancia de la clase <see cref="Usuario"/>.
    /// Este constructor es necesario para permitir la deserialización desde JSON.
    /// </summary>
    public Usuario()
    {
    }

    /// <summary>
    /// Obtiene o establece el identificador único del usuario.
    /// </summary>
    [JsonPropertyName("id")]
    public int id { get; set; }

    /// <summary>
    /// Obtiene o establece el nombre completo del usuario.
    /// </summary>
    [JsonPropertyName("name")]
    public string name { get; set; }

    /// <summary>
    /// Obtiene o establece el nombre de usuario.
    /// </summary>
    [JsonPropertyName("username")]
    public string username { get; set; }

    /// <summary>
    /// Obtiene o establece la dirección de correo electrónico del usuario.
    /// </summary>
    [JsonPropertyName("email")]
    public string email { get; set; }

    /// <summary>
    /// Obtiene o establece la dirección del usuario.
    /// </summary>
    [JsonPropertyName("address")]
    public Address address { get; set; }

    /// <summary>
    /// Obtiene o establece el número telefónico del usuario.
    /// </summary>
    [JsonPropertyName("phone")]
    public string phone { get; set; }

    /// <summary>
    /// Obtiene o establece el sitio web del usuario.
    /// </summary>
    [JsonPropertyName("website")]
    public string website { get; set; }

    /// <summary>
    /// Obtiene o establece la empresa a la que pertenece el usuario.
    /// </summary>
    [JsonPropertyName("company")]
    public Company company { get; set; }
}


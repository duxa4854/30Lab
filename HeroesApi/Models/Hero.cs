using System.Text.Json.Serialization;

namespace HeroesApi.Models;

public class Hero {
    public int Id { get; set; }

    // Будет сериализовано как "name" благодаря атрибуту
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    public string RealName { get; set; } = string.Empty;

    // Enum будет преобразован в строку ("Marvel"/"DC") благодаря настройкам JsonSerializerOptions в контроллере или глобально
    public Universe Universe { get; set; }

    public int PowerLevel { get; set; }

    public List<string> Powers { get; set; } = new();

    public Weapon? Weapon { get; set; }

    // Это поле НЕ попадет в JSON ответ благодаря [JsonIgnore]
    [JsonIgnore]
    public string? InternalNotes { get; set; }
}

public enum Universe {
    Marvel,
    DC
}

public class Weapon {
    public string Name { get; set; } = string.Empty;
    public bool IsRanged { get; set; }
}
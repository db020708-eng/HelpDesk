using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using HelpDesk.Models;

namespace HelpDesk.Services;

public class JsonStorage
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _options;

    public JsonStorage(string filePath)
    {
        _filePath = filePath;
        _options = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            Converters = { new JsonStringEnumConverter() }
        };
    }

    public string FilePath => _filePath;

    public void Save(HelpDeskData data)
    {
        var json = JsonSerializer.Serialize(data, _options);
        File.WriteAllText(_filePath, json);
    }

    public HelpDeskData Load()
    {
        if (!File.Exists(_filePath))
            return new HelpDeskData();

        var json = File.ReadAllText(_filePath);
        if (string.IsNullOrWhiteSpace(json))
            return new HelpDeskData();

        return JsonSerializer.Deserialize<HelpDeskData>(json, _options) ?? new HelpDeskData();
    }
}

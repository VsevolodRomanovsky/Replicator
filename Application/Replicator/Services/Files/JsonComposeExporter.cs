using Newtonsoft.Json;
using Replicator.Contracts.Services.Execution.Files;
using Replicator.ViewModels;

namespace Replicator.Services.Files;

public class JsonComposeExporter: IJsonComposeExporter
{
    public async Task SaveComposeAsync(AmsrComposeViewModel composeViewModel, string composeFilePath)
    {
        var json = JsonConvert.SerializeObject(composeViewModel, Formatting.Indented);
        await File.WriteAllTextAsync(composeFilePath, json);
    }

    /// <summary>
    /// Читает и десериализует файл compose.json.
    /// </summary>
    /// <param name="composeFilePath">Путь к файлу compose.json.</param>
    /// <returns>Десериализованная модель AmsrComposeViewModel или null, если файл не найден.</returns>
    public async Task<AmsrComposeViewModel?> ReadComposeAsync(string composeFilePath)
    {
        if (!File.Exists(composeFilePath))
        {
            return null;
        }

        var json = await File.ReadAllTextAsync(composeFilePath);
        return JsonConvert.DeserializeObject<AmsrComposeViewModel>(json);
    }
}
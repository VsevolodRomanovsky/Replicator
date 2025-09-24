using System.Text;
using Extensions;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Replicator.Contracts.Services.Execution.Files;
using Replicator.Contracts.Services.Execution.Files.Json;
using Replicator.Dtos.Attributes;
using Replicator.Models;
using Replicator.Common.Helpers;

namespace Replicator.Services.Files;

public class JsonDataExporter(ILogger<JsonDataExporter> logger): IJsonDataExporter
{
    public async Task<IPagedJsonWriter> CreatePagedWriterAsync(string dataFilePath, PackageMetadataAttributesDto metadata)
    {
        var writer = new PagedJsonWriter(dataFilePath, metadata, logger);
        await writer.InitializeAsync();
        return writer;
    }
    
    // Внутренний класс, реализующий логику потоковой записи.
    private class PagedJsonWriter : IPagedJsonWriter
    {
        private readonly PackageMetadataAttributesDto _metadata;
        private readonly ILogger _logger;
        private readonly StreamWriter? _streamWriter;
        private readonly JsonTextWriter? _jsonWriter;
        private readonly JsonSerializer? _serializer;
        
        public int TotalRowsWritten { get; private set; }

        internal PagedJsonWriter(string filePath, PackageMetadataAttributesDto metadata, ILogger logger)
        {
            _metadata = metadata ?? throw new ArgumentNullException(nameof(metadata));
            _logger = logger;
            
            var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write, 
                FileShare.None, bufferSize: 65536, useAsync: true);
            
            _streamWriter = new StreamWriter(fileStream, Encoding.UTF8);
            _jsonWriter = new JsonTextWriter(_streamWriter);
            
            _serializer = JsonSerializer.Create(new JsonSerializerSettings
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                NullValueHandling = NullValueHandling.Ignore,
                Formatting = Formatting.None,
                DateTimeZoneHandling = DateTimeZoneHandling.Utc,
                Converters = new List<JsonConverter> { new TruncatingDecimalJsonConverter() }
            });
        }
        
        internal async Task InitializeAsync()
        {
            var exportMetadata = CreateExportMetadata(_metadata);
            await _jsonWriter!.WriteStartObjectAsync(); // {
            await _jsonWriter.WritePropertyNameAsync("Metadata");
            
            _serializer!.Serialize(_jsonWriter, exportMetadata);
            
            await _jsonWriter.WritePropertyNameAsync("Data");
            await _jsonWriter.WriteStartArrayAsync(); // [
        }
        
        public async Task WritePageAsync(IEnumerable<Dictionary<string, object?>> dataPage)
        {
            ArgumentNullException.ThrowIfNull(dataPage);
            
            foreach (var row in dataPage)
            {
                var filteredRow = row!.FilterRelationalFields()
                    .Where(kvp => kvp.Value != null)
                    .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
                
                _serializer!.Serialize(_jsonWriter!, filteredRow);
                TotalRowsWritten++;
            }
            await _jsonWriter!.FlushAsync();
        }
        
        public async ValueTask DisposeAsync()
        {
            if (_jsonWriter != null)
            {
                try
                {
                    await _jsonWriter.WriteEndArrayAsync();   // ]
                    await _jsonWriter.WriteEndObjectAsync();  // }
                    await _jsonWriter.CloseAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Ошибка при финализации JSON файла.");
                }
            }
            if (_streamWriter != null)
            {
                await _streamWriter.DisposeAsync();
            }
        }
        
        private ExportMetadata CreateExportMetadata(PackageMetadataAttributesDto metadata) => new()
        {
            DataFileGuid = metadata.PackageId,
            AppCode = metadata.AppCode ?? throw new NullReferenceException("AppCode is null"),
            AppObjectGuid = metadata.AppObjectGuid,
            AppObjectDefGuid = metadata.AppObjectDefGuid,
            RunDate = metadata.ExportStartDate,
            Created = metadata.RunDate,
            Finished = DateTime.UtcNow
        };
    }
}
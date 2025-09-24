using Microsoft.Extensions.Logging;
using Replicator.Common.Validators;
using Replicator.Contracts.Factories;
using Replicator.Contracts.Validators;

namespace Replicator.Factories;

public class ImportValidatorFactory(ILoggerFactory loggerFactory) : IImportValidatorFactory
{
    public IImportValidator Create(string schemaFilePath)
    {
        var logger = loggerFactory.CreateLogger<ImportValidator>();
        return new ImportValidator(logger, schemaFilePath);
    }
}
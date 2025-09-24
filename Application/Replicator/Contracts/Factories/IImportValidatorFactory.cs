using Replicator.Contracts.Validators;

namespace Replicator.Contracts.Factories;

public interface IImportValidatorFactory
{
    IImportValidator Create(string schemaFilePath);
}
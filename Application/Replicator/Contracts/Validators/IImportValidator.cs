namespace Replicator.Contracts.Validators;

public interface IImportValidator
{
    List<Dictionary<string, object?>> ValidateAndPrepareData(List<Dictionary<string, object?>> data);
}
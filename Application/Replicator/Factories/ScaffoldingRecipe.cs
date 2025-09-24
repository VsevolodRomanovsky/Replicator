using Microsoft.EntityFrameworkCore;

namespace Replicator.Factories;

/// <summary>
/// Record для хранения информации, необходимой для воссоздания DbContext.
/// </summary>
public record ScaffoldingRecipe(Type ContextType, DbContextOptions Options);
using Application.Base.Factories.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Querying;

namespace Replicator.Factories;

public class DynamicQueryBuilderFactory(ILoggerFactory loggerFactory) : IDynamicQueryBuilderFactory<DynamicQueryBuilder>
{
    public DynamicQueryBuilder Create(DbContext dbContext)
    {
        var loggerForBuilder = loggerFactory.CreateLogger<DynamicQueryBuilder>();
        
        return new DynamicQueryBuilder(dbContext, loggerForBuilder);
    }
}
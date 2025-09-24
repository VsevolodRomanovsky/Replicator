using Microsoft.EntityFrameworkCore;

namespace Application.Base.Factories.Contracts;

public interface IDynamicQueryBuilderFactory<out T>
{
    T Create(DbContext dbContext);
}
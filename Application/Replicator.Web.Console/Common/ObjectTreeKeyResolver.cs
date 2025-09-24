using AutoMapper;
using Domain.Entities.Replicator;
using Replicator.Web.Console.Abstractions.Common;
using Replicator.Web.Console.DTOs.ObjectTree;

namespace Replicator.Web.Console.Common;

public class ObjectTreeKeyResolver(IDeterministicGuidGenerator guidGenerator) : IValueResolver<ObjectTree, ObjectTreeDto, Guid>
{
  
    public Guid Resolve(ObjectTree source, ObjectTreeDto destination, Guid destMember, ResolutionContext context)
    {
        // Для базового узла "ObjectTree", его реальный ID сущности совпадает с его ID в дереве.
        // Поэтому мы передаем source.ObjectTreeId дважды.
        return guidGenerator.Create(
            source.ObjectTreeId,            // ID узла в дереве
            source.ObjectTreeId    // Контекст (код типа)
        );
    }
}
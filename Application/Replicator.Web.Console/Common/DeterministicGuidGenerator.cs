using System.Security.Cryptography;
using System.Text;
using Replicator.Web.Console.Abstractions.Common;

namespace Replicator.Web.Console.Common;

public class DeterministicGuidGenerator: IDeterministicGuidGenerator
{
    private static readonly Guid AppNamespace = new("f4a4a4a4-c01b-410a-9d93-3d0277f2405a");
    
    public Guid Create(Guid objectTreeId, Guid objectId)
    {
        var uniqueName = $"{objectTreeId:D}:{objectId:D}";
        return Create(AppNamespace, uniqueName);
    }
    /// <summary>
    /// Стандартная реализация алгоритма для генерации Guid версии 5 (RFC 4122).
    /// </summary>
    private static Guid Create(Guid namespaceId, string name)
    {
        if (string.IsNullOrEmpty(name))
            throw new ArgumentNullException(nameof(name));
        
        // Преобразуем имя и пространство имен в байты
        var nameBytes = Encoding.UTF8.GetBytes(name);
        var namespaceBytes = namespaceId.ToByteArray();
        
        // Guid в .NET хранится в смешанном порядке байт (mixed-endian).
        // Для хэширования по стандарту RFC 4122 требуется big-endian.
        SwapByteOrder(namespaceBytes); 
        
        // Вычисляем хэш
        byte[] hash;
        using (var sha1 = SHA1.Create())
        {
            sha1.TransformBlock(namespaceBytes, 0, namespaceBytes.Length, null, 0);
            sha1.TransformFinalBlock(nameBytes, 0, nameBytes.Length);
            hash = sha1.Hash!;
        }

        // Собираем новый Guid из хэша
        var newGuid = new byte[16];
        Array.Copy(hash, 0, newGuid, 0, 16);
        
        // Устанавливаем биты версии (5) и варианта (RFC 4122)
        newGuid[6] = (byte)((newGuid[6] & 0x0F) | (5 << 4)); // version 5
        newGuid[8] = (byte)((newGuid[8] & 0x3F) | 0x80);      // variant RFC 4122

        // Снова меняем порядок байт, чтобы соответствовать формату Guid в .NET
        SwapByteOrder(newGuid);
        return new Guid(newGuid);
    }
    
    /// <summary>
    /// Вспомогательный метод для конвертации порядка байт между big-endian (RFC 4122)
    /// и mixed-endian (.NET).
    /// </summary>
    private static void SwapByteOrder(byte[] guid)
    {
        SwapBytes(guid, 0, 3);
        SwapBytes(guid, 1, 2);
        SwapBytes(guid, 4, 5);
        SwapBytes(guid, 6, 7);
    }

    private static void SwapBytes(byte[] guid, int left, int right)
    {
        (guid[left], guid[right]) = (guid[right], guid[left]);
    }
}
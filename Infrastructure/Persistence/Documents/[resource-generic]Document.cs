using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace [assembly-generic].Infrastructure.Persistence.Documents;

public sealed class [resource-generic]Document
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public string TenantId { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace CatalogService.Models
{
    public class Gift
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public CategorySnapshot Category { get; set; }
        public DonorSnapshot Donor { get; set; }
        public string WinnerId { get; set; }
        public bool IsDrawn { get; set; }
    }

    public class CategorySnapshot
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }

    public class DonorSnapshot
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }
}

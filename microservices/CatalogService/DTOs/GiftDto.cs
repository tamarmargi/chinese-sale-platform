namespace CatalogService.DTOs
{
    public class GiftDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public CategorySnapshotDto Category { get; set; }
        public DonorSnapshotDto Donor { get; set; }
        public string WinnerId { get; set; }
        public bool IsDrawn { get; set; }
    }

    public class GiftCreateDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public string CategoryId { get; set; }
        public string DonorId { get; set; }
    }

    public class CategorySnapshotDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }

    public class DonorSnapshotDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }
}

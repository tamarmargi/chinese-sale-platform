namespace OrderService.DTOs
{
    public class PurchaseDto
    {
        public int Id { get; set; }
        public string BuyerId { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime OrderDate { get; set; }
        public bool IsDraft { get; set; }
        public List<PurchasePackageDto> PurchasePackages { get; set; }
    }

    public class PurchaseCreateDto
    {
        public string BuyerId { get; set; }
        public List<PackagePurchaseDto> Packages { get; set; }
    }

    public class PackagePurchaseDto
    {
        public int PackageId { get; set; }
        public int Quantity { get; set; }
    }

    public class PurchasePackageDto
    {
        public int PackageId { get; set; }
        public string PackageName { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}

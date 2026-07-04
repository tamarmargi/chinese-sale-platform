namespace RaffleService.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public int PurchaseId { get; set; }
        public int GiftId { get; set; }
        public int Quantity { get; set; }
    }
}

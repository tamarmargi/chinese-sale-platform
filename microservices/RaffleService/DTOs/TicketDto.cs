namespace RaffleService.DTOs
{
    public class TicketDto
    {
        public int Id { get; set; }
        public int PurchaseId { get; set; }
        public int GiftId { get; set; }
        public int Quantity { get; set; }
    }

    public class TicketCreateDto
    {
        public int PurchaseId { get; set; }
        public int GiftId { get; set; }
        public int Quantity { get; set; }
    }
}

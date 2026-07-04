namespace RaffleService.DTOs
{
    public class DrawDto
    {
        public int GiftId { get; set; }
    }

    public class WinnerDto
    {
        public int GiftId { get; set; }
        public string UserId { get; set; }
        // We might want to include more user details here,
        // but that would require a call to the IdentityService.
        // For now, just the ID.
    }
}

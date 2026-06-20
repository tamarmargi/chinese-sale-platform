using server.DTOs;
using server.Models;
using System.Threading.Tasks;

namespace server.Interfaces
{
    public interface IGiftService
    {
        Task<IEnumerable<GiftResponseDto>> GetAll();
        Task<GiftResponseDto> GetById(int id);
        Task<GiftResponseDto> AddGift(GiftCreateDto gift);
        Task<GiftResponseDto> UpdateGift(int giftId,GiftUpdateDto gift);
        Task<bool> DeleteGift(int id);
        Task<GiftResponseDto> Lottery(int giftId);
        Task<byte[]> GenerateWinnersReport();
        Task<IEnumerable<GiftResponseDto>> FilterGifts(string? giftName, int? categoryId, string? donorName, int? buyersCount);
    }
}

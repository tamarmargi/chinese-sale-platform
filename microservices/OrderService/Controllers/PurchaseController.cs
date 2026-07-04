using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderService.Data;
using OrderService.DTOs;
using OrderService.Models;

namespace OrderService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PurchaseController : ControllerBase
    {
        private readonly OrdersDbContext _context;

        public PurchaseController(OrdersDbContext context)
        {
            _context = context;
        }

        [HttpGet("by-buyer/{buyerId}")]
        public async Task<ActionResult<IEnumerable<PurchaseDto>>> GetByBuyerId(string buyerId)
        {
            var purchases = await _context.Purchases
                .Include(p => p.PurchasePackages)
                .ThenInclude(pp => pp.Package)
                .Where(p => p.BuyerId == buyerId)
                .ToListAsync();

            var purchaseDtos = purchases.Select(p => new PurchaseDto
            {
                Id = p.Id,
                BuyerId = p.BuyerId,
                OrderDate = p.OrderDate,
                TotalAmount = p.TotalAmount,
                IsDraft = p.IsDraft,
                PurchasePackages = p.PurchasePackages.Select(pp => new PurchasePackageDto
                {
                    PackageId = pp.PackageId,
                    PackageName = pp.Package.Name,
                    Quantity = pp.Quantity,
                    Price = pp.Package.Price
                }).ToList()
            });

            return Ok(purchaseDtos);
        }

        [HttpPost]
        public async Task<ActionResult<PurchaseDto>> CreatePurchase(PurchaseCreateDto createDto)
        {
            var packageIds = createDto.Packages.Select(p => p.PackageId).ToList();
            var packages = await _context.Packages.Where(p => packageIds.Contains(p.Id)).ToListAsync();

            if (packages.Count != packageIds.Count)
            {
                return BadRequest("One or more packages not found.");
            }

            var totalAmount = 0m;
            var purchasePackages = new List<PurchasePackage>();

            foreach (var packagePurchase in createDto.Packages)
            {
                var package = packages.First(p => p.Id == packagePurchase.PackageId);
                totalAmount += package.Price * packagePurchase.Quantity;
                purchasePackages.Add(new PurchasePackage
                {
                    PackageId = package.Id,
                    Quantity = packagePurchase.Quantity
                });
            }

            var purchase = new Purchase
            {
                BuyerId = createDto.BuyerId,
                OrderDate = DateTime.UtcNow,
                TotalAmount = totalAmount,
                IsDraft = false,
                PurchasePackages = purchasePackages
            };

            _context.Purchases.Add(purchase);
            await _context.SaveChangesAsync();

            // This is where you would typically publish an event to a message bus
            // for the RaffleService to create the tickets.
            // For now, we'll just return the created purchase.

            var purchaseDto = new PurchaseDto
            {
                Id = purchase.Id,
                BuyerId = purchase.BuyerId,
                OrderDate = purchase.OrderDate,
                TotalAmount = purchase.TotalAmount,
                IsDraft = purchase.IsDraft,
                PurchasePackages = purchase.PurchasePackages.Select(pp => new PurchasePackageDto
                {
                    PackageId = pp.PackageId,
                    PackageName = packages.First(p => p.Id == pp.PackageId).Name,
                    Quantity = pp.Quantity,
                    Price = packages.First(p => p.Id == pp.PackageId).Price
                }).ToList()
            };

            return CreatedAtAction(nameof(GetByBuyerId), new { buyerId = purchase.BuyerId }, purchaseDto);
        }
    }
}

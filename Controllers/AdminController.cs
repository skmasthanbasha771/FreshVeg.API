using FreshVeg.API.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FreshVeg.API.Controllers
{
    [ApiController]
    [Route("api/admin")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet("vendors/pending")]
        public IActionResult GetPendingVendors()
        {
            var vendors = _context.Vendors
                .Where(v => v.IsApproved == false)
                .Select(v => new
                {
                    v.VendorId,
                    v.VendorName,
                    v.ShopName,
                    v.UserId
                })
                .ToList();

            return Ok(vendors);
        }
        [HttpPut("vendors/{id}/approve")]
        public IActionResult ApproveVendor(int id)
        {
            var vendor = _context.Vendors.FirstOrDefault(v => v.VendorId == id);

            if (vendor == null)
                return NotFound("Vendor not found");

            vendor.IsApproved = true;
            _context.SaveChanges();

            return Ok("Vendor approved successfully");
        }
        [HttpGet("dashboard")]
        public IActionResult AdminDashboard()
        {
            var totalUsers = _context.Users.Count();
            var totalVendors = _context.Vendors.Count();
            var pendingVendors = _context.Vendors.Count(v => !v.IsApproved);
            var approvedVendors = _context.Vendors.Count(v => v.IsApproved);
            var totalVegetables = _context.Vegetables.Count();

            return Ok(new
            {
                totalUsers,
                totalVendors,
                pendingVendors,
                approvedVendors,
                totalVegetables
            });
        }
        [HttpGet("orders")]
        public IActionResult GetAllOrders()
        {
            var orders = _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Vegetable)
                        .ThenInclude(v => v.Vendor)
                .Select(o => new
                {
                    o.OrderId,
                    o.OrderDate,
                    o.Status,
                    o.TotalAmount,
                    Items = o.OrderItems.Select(oi => new
                    {
                        VegetableName = oi.Vegetable.Name,
                        VendorName = oi.Vegetable.Vendor.VendorName,
                        oi.Quantity,
                        oi.Price
                    })
                })
                .ToList();

            return Ok(orders);
        }
        [HttpGet("reports/summary")]
        public IActionResult OrderSummaryReport()
        {
            var totalOrders = _context.Orders.Count();
            var deliveredOrders = _context.Orders.Count(o => o.Status == "Delivered");
            var placedOrders = _context.Orders.Count(o => o.Status == "Placed");

            var totalRevenue = _context.Orders
                .Where(o => o.Status == "Delivered")
                .Sum(o => (decimal?)o.TotalAmount) ?? 0;

            return Ok(new
            {
                totalOrders,
                placedOrders,
                deliveredOrders,
                totalRevenue
            });
        }
        [HttpGet("reports/vendor-revenue")]
        public IActionResult VendorRevenueReport()
        {
            var report = _context.OrderItems
                .Include(oi => oi.Vegetable)
                    .ThenInclude(v => v.Vendor)
                .GroupBy(oi => oi.Vegetable.Vendor.VendorName)
                .Select(g => new
                {
                    VendorName = g.Key,
                    TotalSales = g.Sum(x => x.Price)
                })
                .ToList();

            return Ok(report);
        }



    }
}

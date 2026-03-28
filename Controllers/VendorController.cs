using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using FreshVeg.API.Data;
using FreshVeg.API.DTOs;
using FreshVeg.API.Models;
using Microsoft.EntityFrameworkCore;

namespace FreshVeg.API.Controllers
{
    [ApiController]
    [Route("api/Vendor")]
    [Authorize(Roles = "Vendor")]
    public class VendorController : ControllerBase
    {
        private readonly AppDbContext _context;

        public VendorController(AppDbContext context)
        {
            _context = context;
        }

        //CREATE VENDOR PROFILE
        [HttpPost("create")]
        public IActionResult CreateVendor(VendorDto model)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            if (_context.Vendors.Any(v => v.UserId == userId))
                return BadRequest("Vendor already exists");

            var vendor = new Vendor
            {
                UserId = userId,
                VendorName = model.VendorName,
                ShopName = model.ShopName,
                IsApproved = false
            };

            _context.Vendors.Add(vendor);
            _context.SaveChanges();

            return Ok("Vendor profile created");
        }
        [HttpPut("update")]
        public IActionResult UpdateVendor(VendorDto model)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var vendor = _context.Vendors.FirstOrDefault(v => v.UserId == userId);
            if (vendor == null)
                return NotFound("Vendor not found");

            vendor.VendorName = model.VendorName;
            vendor.ShopName = model.ShopName;

            _context.SaveChanges();

            return Ok("Vendor profile updated");
        }


        // ADD VEGETABLE
        //[HttpPost("add-vegetable")]
        //public IActionResult AddVegetable(AddVegetableDto model)
        //{
        //    var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

        //    var vendor = _context.Vendors
        //        .FirstOrDefault(v => v.UserId == userId);

        //    if (vendor == null)
        //        return BadRequest("Vendor profile not created");

        //    var veg = new Vegetable
        //    {
        //        Name = model.Name,
        //        PricePerKg = model.PricePerKg,
        //        VendorId = vendor.VendorId 
        //    };

        //    _context.Vegetables.Add(veg);
        //    _context.SaveChanges();

        //    return Ok("Vegetable added successfully");
        //}
        [HttpGet("status")]
        public IActionResult GetVendorStatus()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var vendor = _context.Vendors.FirstOrDefault(v => v.UserId == userId);
            if (vendor == null)
                return NotFound("Vendor profile not found");

            return Ok(new
            {
                vendor.VendorName,
                vendor.ShopName,
                vendor.IsApproved
            });
        }
        [HttpGet("dashboard")]
        public IActionResult Dashboard()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var vendor = _context.Vendors.FirstOrDefault(v => v.UserId == userId);

            if (vendor == null)
                return BadRequest("Vendor profile not created");

            if (!vendor.IsApproved)
            {
                return StatusCode(403, "Vendor not approved by admin");
            }


            return Ok(new
            {
                message = "Welcome Vendor",
                vendor.VendorName,
                vendor.ShopName
            });
        }

        [HttpPost("add-vegetable")]
        public IActionResult AddVegetable(AddVegetableDto model)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var vendor = _context.Vendors.FirstOrDefault(v => v.UserId == userId);

            if (vendor == null)
                return BadRequest("Vendor profile not created");

            if (!vendor.IsApproved)
            {
                return StatusCode(403, "Vendor not approved by admin");
            }


            var veg = new Vegetable
            {
                Name = model.Name,
                PricePerKg = model.PricePerKg,
                VendorId = vendor.VendorId
            };

            _context.Vegetables.Add(veg);
            _context.SaveChanges();

            return Ok("Vegetable added successfully");
        }
        [HttpGet("orders")]
        public IActionResult GetVendorOrders()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var vendor = _context.Vendors.FirstOrDefault(v => v.UserId == userId);
            if (vendor == null)
                return BadRequest("Vendor profile not found");

            if (!vendor.IsApproved)
                return StatusCode(403, "Vendor not approved by admin");

            var orders = _context.OrderItems
                .Include(oi => oi.Order)
                .Include(oi => oi.Vegetable)
                .Where(oi => oi.Vegetable.VendorId == vendor.VendorId)
                .Select(oi => new
                {
                    oi.OrderId,
                    OrderDate = oi.Order.OrderDate,
                    oi.Order.Status,
                    VegetableName = oi.Vegetable.Name,
                    oi.Quantity,
                    oi.Price
                })
                .ToList();

            return Ok(orders);
        }
    }
}

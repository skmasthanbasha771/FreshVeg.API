using FreshVeg.API.Data;
using FreshVeg.API.DTOs;
using FreshVeg.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FreshVeg.API.Controllers
{
    [ApiController]
    [Route("api/customer")]
    [Authorize(Roles = "Customer")]
    public class CustomerController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CustomerController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("products")]
        public IActionResult GetProducts()
        {
            var products = _context.Vegetables
                .Include(v => v.Vendor) 
                .Where(v => v.Vendor.IsApproved == true)
                .Select(v => new
                {
                    v.VegetableId,
                    v.Name,
                    v.PricePerKg,
                    VendorName = v.Vendor.VendorName,
                    ShopName = v.Vendor.ShopName
                })
                .ToList();

            return Ok(products);
        }
        [HttpPost("place-order")]
        public IActionResult PlaceOrder(PlaceOrderDto model)
        {
            var customerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            if (model.Items == null || !model.Items.Any())
                return BadRequest("Order items required");

            decimal totalAmount = 0;
            var orderItems = new List<OrderItem>();

            foreach (var item in model.Items)
            {
                var veg = _context.Vegetables.FirstOrDefault(v => v.VegetableId == item.VegetableId);

                if (veg == null)
                    return BadRequest("Invalid vegetable");

                var price = veg.PricePerKg * item.Quantity;
                totalAmount += price;

                orderItems.Add(new OrderItem
                {
                    VegetableId = veg.VegetableId,
                    Quantity = item.Quantity,
                    Price = price
                });
            }

            var order = new Order
            {
                CustomerId = customerId,
                OrderDate = DateTime.Now,
                TotalAmount = totalAmount,
                Status = "Placed",
                OrderItems = orderItems
            };

            _context.Orders.Add(order);
            _context.SaveChanges();

            return Ok(new
            {
                message = "Order placed successfully",
                order.OrderId,
                totalAmount
            });
        }



    }
}

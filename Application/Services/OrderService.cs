using Application.DTOs;
using Domain.Entities;
using Infrastruture.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Application.Services;

public class OrderService
{
    private readonly AppDbContext _context;

    public OrderService(AppDbContext context)
    {
        _context = context;
    }
    
    public async Task<Order> CreateAsync(int userId, OrderDto dto)
    {
        var product = await _context.Products.FindAsync(dto.ProductId);
        if (product == null)
            throw new Exception("Product not found");

        var order = new Order
        {
            UserId = userId,
            ProductId = dto.ProductId,
            Quantity = dto.Quantity,
            TotalPrice = product.Price * dto.Quantity
        };

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        return order;
    }
    
    public async Task<List<Order>> GetUserOrders(int userId)
    {
        return await _context.Orders
            .Include(o => o.Product)
            .Where(o => o.UserId == userId)
            .ToListAsync();
    }

    
    public async Task<Order?> UpdateAsync(int userId, int orderId, OrderDto dto)
    {
        var order = await _context.Orders.FindAsync(orderId);
        if (order == null || order.UserId != userId)
            return null;

        var product = await _context.Products.FindAsync(dto.ProductId);
        if (product == null) return null;

        order.ProductId = dto.ProductId;
        order.Quantity = dto.Quantity;
        order.TotalPrice = product.Price * dto.Quantity;

        await _context.SaveChangesAsync();
        return order;
    }

    public async Task<bool> DeleteAsync(int userId, int orderId)
    {
        var order = await _context.Orders.FindAsync(orderId);
        if (order == null || order.UserId != userId)
            return false;

        _context.Orders.Remove(order);
        await _context.SaveChangesAsync();
        return true;
    }

    
    public async Task<bool> CancelAsync(int orderId)
    {
        var order = await _context.Orders.FindAsync(orderId);
        if (order == null) return false;

        order.Status = "Cancelled";
        await _context.SaveChangesAsync();
        return true;
    }
}

using Microsoft.EntityFrameworkCore;
using NextPizza.Data.Interfaces;
using NextPizza.Data.Models;

namespace NextPizza.Data.Repositories;

public class OrderDetailRepository : IOrderDetailRepository
{
    private readonly AppDbContext _context;
    
    public OrderDetailRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(OrderDetail orderDetail)
    {
        await _context.OrderDetails.AddAsync(orderDetail);
        await _context.SaveChangesAsync();
    }

    public async Task<OrderDetail> GetByIdAsync(int id)
    {
        return await _context.OrderDetails.FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<IEnumerable<OrderDetail>> GetAllAsync()
    {
        return await _context.OrderDetails.ToListAsync();
    }

    public async Task UpdateAsync(OrderDetail orderDetail)
    {
        _context.OrderDetails.Update(orderDetail);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(OrderDetail orderDetail)
    {
        _context.OrderDetails.Remove(orderDetail);
        await _context.SaveChangesAsync();
    }
}

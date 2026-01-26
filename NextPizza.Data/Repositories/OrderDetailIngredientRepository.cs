using Microsoft.EntityFrameworkCore;
using NextPizza.Data.Interfaces;
using NextPizza.Data.Models;

namespace NextPizza.Data.Repositories;

public class OrderDetailIngredientRepository : IOrderDetailIngredientRepository
{
    private readonly AppDbContext _context;
    
    public OrderDetailIngredientRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(OrderDetailIngredient orderDetailIngredient)
    {
        await _context.OrderDetailIngredients.AddAsync(orderDetailIngredient);
        await _context.SaveChangesAsync();
    }

    public async Task<OrderDetailIngredient> GetByIdAsync(int id)
    {
        return await _context.OrderDetailIngredients.FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<IEnumerable<OrderDetailIngredient>> GetAllAsync()
    {
        return await _context.OrderDetailIngredients.ToListAsync();
    }

    public async Task UpdateAsync(OrderDetailIngredient orderDetailIngredient)
    {
        _context.OrderDetailIngredients.Update(orderDetailIngredient);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(OrderDetailIngredient orderDetailIngredient)
    {
        _context.OrderDetailIngredients.Remove(orderDetailIngredient);
        await _context.SaveChangesAsync();
    }
}

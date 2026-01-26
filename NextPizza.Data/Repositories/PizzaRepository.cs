using Microsoft.EntityFrameworkCore;
using NextPizza.Data.Interfaces;
using NextPizza.Data.Models;

namespace NextPizza.Data.Repositories;

public class PizzaRepository : IPizzaRepository
{
    private readonly AppDbContext _context;
    
    public PizzaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Pizza pizza)
    {
        await _context.Pizzas.AddAsync(pizza);
        await _context.SaveChangesAsync();
    }

    public async Task<Pizza> GetByIdAsync(int id)
    {
        return await _context.Pizzas.FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<IEnumerable<Pizza>> GetAllAsync()
    {
        return await _context.Pizzas.ToListAsync();
    }

    public async Task UpdateAsync(Pizza pizza)
    {
        _context.Pizzas.Update(pizza);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Pizza pizza)
    {
        _context.Pizzas.Remove(pizza);
        await _context.SaveChangesAsync();
    }
}
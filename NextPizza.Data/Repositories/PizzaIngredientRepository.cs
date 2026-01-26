using Microsoft.EntityFrameworkCore;
using NextPizza.Data.Interfaces;
using NextPizza.Data.Models;

namespace NextPizza.Data.Repositories;

public class PizzaIngredientRepository : IPizzaIngredientRepository
{
    private readonly AppDbContext _context;
    
    public PizzaIngredientRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(PizzaIngredient pizzaIngredient)
    {
        await _context.PizzaIngredients.AddAsync(pizzaIngredient);
        await _context.SaveChangesAsync();
    }

    public async Task<PizzaIngredient> GetByIdAsync(int id)
    {
        return await _context.PizzaIngredients.FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<IEnumerable<PizzaIngredient>> GetAllAsync()
    {
        return await _context.PizzaIngredients.ToListAsync();
    }

    public async Task UpdateAsync(PizzaIngredient pizzaIngredient)
    {
        _context.PizzaIngredients.Update(pizzaIngredient);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(PizzaIngredient pizzaIngredient)
    {
        _context.PizzaIngredients.Remove(pizzaIngredient);
        await _context.SaveChangesAsync();
    }
}

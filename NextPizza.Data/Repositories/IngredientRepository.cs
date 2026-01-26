using Microsoft.EntityFrameworkCore;
using NextPizza.Data.Interfaces;
using NextPizza.Data.Models;

namespace NextPizza.Data.Repositories;

public class IngredientRepository : IIngredientRepository
{
    private readonly AppDbContext _context;
    
    public IngredientRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Ingredient ingredient)
    {
        await _context.Ingredients.AddAsync(ingredient);
        await _context.SaveChangesAsync();
    }

    public async Task<Ingredient> GetByIdAsync(int id)
    {
        return await _context.Ingredients.FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<IEnumerable<Ingredient>> GetAllAsync()
    {
        return await _context.Ingredients.ToListAsync();
    }

    public async Task UpdateAsync(Ingredient ingredient)
    {
        _context.Ingredients.Update(ingredient);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Ingredient ingredient)
    {
        _context.Ingredients.Remove(ingredient);
        await _context.SaveChangesAsync();
    }
}

using CurtainShop.Server.Models;
using CurtainShop.Server.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CurtainShop.Server.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDbContext _context;

        public CategoryRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task Add(Category category)
        {
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(Category category)
        {
            category.Delete();
            await _context.SaveChangesAsync();
        }

        public async Task<IQueryable<Category>> GetAll(params string[] includes)
            => _context.Categories
                .Where(c => !c.IsDelete)
                .Includes(includes);

        public async Task<Category> GetById(Guid id, params string[] includes)
        {
            return await _context.Categories
                .Where(c => c.Id == id && !c.IsDelete)
                .Includes(includes)
                .FirstOrDefaultAsync();
        }

        public async Task Update(Category category)
        {
            _context.Categories.Update(category);
            await _context.SaveChangesAsync();
        }
    }
}

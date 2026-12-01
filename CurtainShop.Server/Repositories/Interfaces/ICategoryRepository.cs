using CurtainShop.Server.Models;

namespace CurtainShop.Server.Repositories.Interfaces
{
    public interface ICategoryRepository
    {
        public Task Add(Category category);
        public Task Update(Category category);
        public Task Delete(Category category);
        public Task<Category> GetById(Guid id, params string[] includes);
        public Task<IQueryable<Category>> GetAll(params string[] includes);
    }
}

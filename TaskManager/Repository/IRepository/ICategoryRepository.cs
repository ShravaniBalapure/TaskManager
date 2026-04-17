using TaskManager.Models;

namespace TaskManager.Repository.IRepository
{
    public interface ICategoryRepository:IRepository<Category>
    {
        void update(Category category);
    }
}

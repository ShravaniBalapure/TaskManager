using TaskManager.Data;
using TaskManager.Models;
using TaskManager.Repository.IRepository;

namespace TaskManager.Repository
{
    public class CategoryRepository: Repository<Category>, ICategoryRepository
    {
        
        private AppDbContext _db;
        private Category _category1;
        public CategoryRepository(AppDbContext db) : base(db)
        {
            _db = db;
           
        }

        public Category GetById(int id)
        {
            return dbSet.Find(id);
        }




        void ICategoryRepository.update(Category category)
        {
            _db.Update(category);
        }

        
    }
}



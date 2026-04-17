using TaskManager.Data;
using TaskManager.Models;
using TaskManager.Repository.IRepository;

namespace TaskManager.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private AppDbContext _db;
        public ICategoryRepository Category { get; private set; }


        public ITaskRepository Task { get; private set; }

        public UnitOfWork(AppDbContext db, ICategoryRepository category,ITaskRepository task)
        {
            _db = db;
            
            Category = new CategoryRepository(_db);
            Task = new TaskRepository(_db);
        }

        public void Save()
        {
            _db.SaveChanges();
        }
        

        public void Add(TaskItem taskItem)
        {
            _db.Add(new TaskItem());
        }

        //public void Update(TaskItem taskItem)
        //{
        //   _db.Update(taskItem);
        //}
    }
}

using System.Linq.Expressions;
using TaskManager.Data;

using TaskManager.Models;
using TaskManager.Repository.IRepository;

namespace TaskManager.Repository
{

    public class TaskRepository : Repository<TaskItem>,ITaskRepository
    {
        private readonly AppDbContext _db;
        public TaskRepository(AppDbContext db) : base(db)
        {
            _db = db;
        }

        public void update(TaskItem task)
        {
            var objFromDb = _db.TaskItems.FirstOrDefault(s => s.Id == task.Id);
        }

        void ITaskRepository.update(TaskItem task)
        {
            var objFromDb = _db.TaskItems.FirstOrDefault(s => s.Id == task.Id);
            if (objFromDb != null)
            {
                objFromDb.Title = task.Title;
                objFromDb.Description = task.Description;
                objFromDb.DueDate = task.DueDate;
                objFromDb.TaskPriority = task.TaskPriority;
                objFromDb.CategoryId = task.CategoryId;
                _db.SaveChanges();
            }
        }

    }   
}

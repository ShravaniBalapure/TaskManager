using TaskManager.Models;

namespace TaskManager.Repository.IRepository
{
    public interface IUnitOfWork
    {
        ITaskRepository Task { get; }
        ICategoryRepository Category { get; }
        
         void Save();
        void Add(TaskItem taskItem);
        //void Update(TaskItem taskItem);
    }
}

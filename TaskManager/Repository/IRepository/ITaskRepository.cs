using TaskManager.Data;
using TaskManager.Models;
using TaskManager.Repository.IRepository;

public interface ITaskRepository: IRepository<TaskItem>
{
    //Task<IEnumerable<TaskItem>> GetAllTasks(string includeProperties);
    //Task<TaskItem?> GetTaskById(int id);
    //Task AddTask(TaskItem task);
    //Task UpdateTask(TaskItem task);
    //Task DeleteTask(TaskItem task);
    ////Task<object> DeleteTask(IEnumerable<TaskItem> taskItem);
    void update(TaskItem task);
    
}
   


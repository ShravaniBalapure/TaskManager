using System.ComponentModel.DataAnnotations.Schema;

namespace TaskManager.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
        public enum Priority
        {
            Low,
            Medium,
            High
        }
        public Priority TaskPriority { get; set; }
        public int CategoryId { get; set; }
        [ForeignKey("CategoryId")]
        public Category Category { get; set; }
        public string ApplicationUserId { get; set; }   
        [ForeignKey("ApplicationUserId")]
        public ApplicationUser ApplicationUser { get; set; }



    }
}

<<<<<<< HEAD
namespace NTierTodoApp.Models
{
    /// <summary>
    /// يمثل نموذج المهمة.
=======
namespace MvcTodoApp.Models
{
    /// <summary>
    /// يمثل نموذج مهمة في التطبيق.
>>>>>>> b732889c38e4c88fe7f2b8b8eab184f04efb32b4
    /// </summary>
    public class TaskItem
    {
        public int Id { get; set; }
<<<<<<< HEAD
        public string Title { get; set; }
=======
        public required string Title { get; set; }
>>>>>>> b732889c38e4c88fe7f2b8b8eab184f04efb32b4
        public bool IsComplete { get; set; }
    }
}
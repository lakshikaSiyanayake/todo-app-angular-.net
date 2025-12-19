using Todo.Api.Models;

namespace Todo.Api.Services
{
    /// <summary>
    /// Manages ToDo items stored in memory.
    /// </summary>
    public interface ITodoService
    {
        IEnumerable<TodoItem> GetAll();
        TodoItem Add(string Title);
        void Delete(Guid id);
    }
}

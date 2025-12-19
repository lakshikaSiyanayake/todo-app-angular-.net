using Todo.Api.Models;

namespace Todo.Api.Services
{
    public class TodoService : ITodoService
    {
        // In memory storage is used intentionally for this exercise.
        // Data resets when the application restarts.
        private readonly List<TodoItem> _items = [];
        public IEnumerable<TodoItem> GetAll() => _items;
        public TodoItem Add(string Title)
        {
            var item = new TodoItem { Title = Title };
            _items.Add(item);
            return item;
        }

        public void Delete(Guid id)
        {
            var item = _items.FirstOrDefault(x=>x.ItemId == id);
            if (item != null) { 
                _items.Remove(item);
            }
        }

    }
}

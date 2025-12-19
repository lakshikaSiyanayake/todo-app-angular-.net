namespace Todo.Api.Models
{
    public class TodoItem
    {
        public Guid ItemId { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = string.Empty;
    }
}

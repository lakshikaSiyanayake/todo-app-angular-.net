using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Todo.Api.Services;

namespace Todo.Api.Tests
{
    public class TodoServiceTests
    {
        [Fact]
        public void Add_ShouldAddTodoItem()
        {
            var service = new TodoService();
            var item = service.Add("Test Item");

            Assert.Single(service.GetAll());
            Assert.Equal("Test Item", item.Title);
        }

    }
}

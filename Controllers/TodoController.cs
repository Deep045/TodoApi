using Microsoft.AspNetCore.Mvc;
using TodoApi.Models;

namespace TodoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoController : ControllerBase
    {
        // In-memory list to store todos (no database needed)
        private static List<TodoItem> _todos = new List<TodoItem>
        {
            new TodoItem { Id = 1, Title = "Learn ASP.NET Web API", Description = "Build a Todo API project", IsCompleted = false },
            new TodoItem { Id = 2, Title = "Push project to GitHub", Description = "Upload code to GitHub repo", IsCompleted = false },
            new TodoItem { Id = 3, Title = "Practice C#", Description = "Do daily C# exercises", IsCompleted = true }
        };

        private static int _nextId = 4;

        // GET: api/todo → Get all todos
        [HttpGet]
        public ActionResult<IEnumerable<TodoItem>> GetAll()
        {
            return Ok(_todos);
        }

        // GET: api/todo/1 → Get single todo by ID
        [HttpGet("{id}")]
        public ActionResult<TodoItem> GetById(int id)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo == null)
                return NotFound(new { message = $"Todo with ID {id} not found." });

            return Ok(todo);
        }

        // POST: api/todo → Create new todo
        [HttpPost]
        public ActionResult<TodoItem> Create([FromBody] TodoItem newTodo)
        {
            if (string.IsNullOrWhiteSpace(newTodo.Title))
                return BadRequest(new { message = "Title is required." });

            newTodo.Id = _nextId++;
            newTodo.CreatedAt = DateTime.Now;
            _todos.Add(newTodo);

            return CreatedAtAction(nameof(GetById), new { id = newTodo.Id }, newTodo);
        }

        // PUT: api/todo/1 → Update existing todo
        [HttpPut("{id}")]
        public ActionResult<TodoItem> Update(int id, [FromBody] TodoItem updatedTodo)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo == null)
                return NotFound(new { message = $"Todo with ID {id} not found." });

            if (string.IsNullOrWhiteSpace(updatedTodo.Title))
                return BadRequest(new { message = "Title is required." });

            todo.Title = updatedTodo.Title;
            todo.Description = updatedTodo.Description;
            todo.IsCompleted = updatedTodo.IsCompleted;

            return Ok(todo);
        }

        // PATCH: api/todo/1/complete → Mark todo as completed
        [HttpPatch("{id}/complete")]
        public ActionResult<TodoItem> MarkComplete(int id)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo == null)
                return NotFound(new { message = $"Todo with ID {id} not found." });

            todo.IsCompleted = true;
            return Ok(todo);
        }

        // DELETE: api/todo/1 → Delete a todo
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo == null)
                return NotFound(new { message = $"Todo with ID {id} not found." });

            _todos.Remove(todo);
            return Ok(new { message = $"Todo with ID {id} deleted successfully." });
        }

        // GET: api/todo/completed → Get only completed todos
        [HttpGet("completed")]
        public ActionResult<IEnumerable<TodoItem>> GetCompleted()
        {
            var completed = _todos.Where(t => t.IsCompleted).ToList();
            return Ok(completed);
        }

        // GET: api/todo/pending → Get only pending todos
        [HttpGet("pending")]
        public ActionResult<IEnumerable<TodoItem>> GetPending()
        {
            var pending = _todos.Where(t => !t.IsCompleted).ToList();
            return Ok(pending);
        }
    }
}

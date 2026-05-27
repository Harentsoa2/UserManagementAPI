using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.DTOs;
using UserManagementAPI.Models;

namespace UserManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private static readonly object UsersLock = new();

    // In-memory storage for this course project.
    // A real production project would usually use a database.
    private static readonly Dictionary<int, User> Users = new()
    {
        [1] = new User
        {
            Id = 1,
            FirstName = "Alice",
            LastName = "Rakoto",
            Email = "alice.rakoto@example.com",
            Department = "HR"
        },
        [2] = new User
        {
            Id = 2,
            FirstName = "John",
            LastName = "Smith",
            Email = "john.smith@example.com",
            Department = "IT"
        }
    };

    private static int _nextId = 3;

    // GET: api/users
    [HttpGet]
    public ActionResult<IEnumerable<User>> GetAll()
    {
        lock (UsersLock)
        {
            var users = Users.Values
                .OrderBy(user => user.Id)
                .ToList();

            return Ok(users);
        }
    }

    // GET: api/users/1
    [HttpGet("{id:int}")]
    public ActionResult<User> GetById(int id)
    {
        lock (UsersLock)
        {
            if (!Users.TryGetValue(id, out var user))
            {
                return NotFound(new
                {
                    error = $"User with ID {id} was not found."
                });
            }

            return Ok(user);
        }
    }

    // POST: api/users
    [HttpPost]
    public ActionResult<User> Create(CreateUserRequest request)
    {
        lock (UsersLock)
        {
            var emailAlreadyExists = Users.Values.Any(user =>
                user.Email.Equals(request.Email, StringComparison.OrdinalIgnoreCase));

            if (emailAlreadyExists)
            {
                return Conflict(new
                {
                    error = $"A user with the email '{request.Email}' already exists."
                });
            }

            var newUser = new User
            {
                Id = _nextId,
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                Email = request.Email.Trim(),
                Department = request.Department.Trim()
            };

            Users.Add(newUser.Id, newUser);
            _nextId++;

            return CreatedAtAction(nameof(GetById), new { id = newUser.Id }, newUser);
        }
    }

    // PUT: api/users/1
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, UpdateUserRequest request)
    {
        lock (UsersLock)
        {
            if (!Users.TryGetValue(id, out var existingUser))
            {
                return NotFound(new
                {
                    error = $"User with ID {id} was not found."
                });
            }

            var emailAlreadyExists = Users.Values.Any(user =>
                user.Id != id &&
                user.Email.Equals(request.Email, StringComparison.OrdinalIgnoreCase));

            if (emailAlreadyExists)
            {
                return Conflict(new
                {
                    error = $"Another user with the email '{request.Email}' already exists."
                });
            }

            existingUser.FirstName = request.FirstName.Trim();
            existingUser.LastName = request.LastName.Trim();
            existingUser.Email = request.Email.Trim();
            existingUser.Department = request.Department.Trim();

            return NoContent();
        }
    }

    // DELETE: api/users/1
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        lock (UsersLock)
        {
            if (!Users.ContainsKey(id))
            {
                return NotFound(new
                {
                    error = $"User with ID {id} was not found."
                });
            }

            Users.Remove(id);

            return NoContent();
        }
    }

    // GET: api/users/test-error
    // This endpoint is only for testing the error-handling middleware.
    [HttpGet("test-error")]
    public IActionResult TestError()
    {
        throw new InvalidOperationException("This is a test exception for the error-handling middleware.");
    }
}

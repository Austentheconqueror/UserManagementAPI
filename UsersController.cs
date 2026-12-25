using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;
using UserManagementAPI.Services;

namespace UserManagementAPI.Controllers;

// ApiController returns HTTP 400 automatically for invalid request models.
[ApiController]
[Route("api/users")]
public sealed class UsersController(UserStore store) : ControllerBase
{
    // GET /api/users
    [HttpGet]
    public ActionResult<IReadOnlyList<User>> GetAll() => Ok(store.GetAll());

    // GET /api/users/1
    [HttpGet("{id:int}")]
    public ActionResult<User> GetById(int id)
    {
        var user = store.GetById(id);
        if (user is null)
            return Problem(statusCode: 404, title: "User not found.");

        return Ok(user);
    }

    // POST /api/users
    [HttpPost]
    public ActionResult<User> Create([FromBody] UserRequest request)
    {
        var (result, user) = store.Create(request);
        if (result == StoreResult.DuplicateEmail)
            return Problem(statusCode: 409, title: "Email already exists.",
                detail: "Use a different email address.");

        return CreatedAtAction(nameof(GetById), new { id = user!.Id }, user);
    }

    // PUT /api/users/1
    [HttpPut("{id:int}")]
    public ActionResult<User> Update(int id, [FromBody] UserRequest request)
    {
        var (result, user) = store.Update(id, request);
        if (result == StoreResult.NotFound)
            return Problem(statusCode: 404, title: "User not found.");
        if (result == StoreResult.DuplicateEmail)
            return Problem(statusCode: 409, title: "Email already exists.",
                detail: "Use a different email address.");

        return Ok(user);
    }

    // DELETE /api/users/1
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        if (!store.Delete(id))
            return Problem(statusCode: 404, title: "User not found.");

        return NoContent();
    }
}

using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

public enum StoreResult { Success, NotFound, DuplicateEmail }

// A single in-memory store for the lifetime of the API process.
// One lock makes checking uniqueness and modifying the collection atomic.
public sealed class UserStore
{
    private readonly object gate = new();
    private readonly Dictionary<int, User> users = new();
    private readonly Dictionary<string, int> emails = new(StringComparer.OrdinalIgnoreCase);
    private int nextId = 1;

    public IReadOnlyList<User> GetAll()
    {
        lock (gate)
            return users.Values.OrderBy(u => u.Id).ToArray();
    }

    public User? GetById(int id)
    {
        lock (gate)
            return users.GetValueOrDefault(id);
    }

    public (StoreResult Result, User? User) Create(UserRequest request)
    {
        lock (gate)
        {
            if (emails.ContainsKey(request.Email))
                return (StoreResult.DuplicateEmail, null);

            int id = nextId++;
            var user = new User(id, request.Name, request.Email);
            users.Add(id, user);
            emails.Add(user.Email, id);
            return (StoreResult.Success, user);
        }
    }

    public (StoreResult Result, User? User) Update(int id, UserRequest request)
    {
        lock (gate)
        {
            if (!users.TryGetValue(id, out var existing))
                return (StoreResult.NotFound, null);

            if (emails.TryGetValue(request.Email, out int owner) && owner != id)
                return (StoreResult.DuplicateEmail, null);

            emails.Remove(existing.Email);
            var updated = new User(id, request.Name, request.Email);
            users[id] = updated;
            emails.Add(updated.Email, id);
            return (StoreResult.Success, updated);
        }
    }

    public bool Delete(int id)
    {
        lock (gate)
        {
            if (!users.Remove(id, out var user))
                return false;

            emails.Remove(user.Email);
            return true;
        }
    }
}

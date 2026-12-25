namespace UserManagementAPI.Models;

// Immutable response model: clients cannot set IDs or change stored users directly.
public sealed record User(int Id, string Name, string Email);

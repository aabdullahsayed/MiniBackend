using MiniBackend.Core.Entities;
using MiniBackend.Core.Enum;

namespace MiniBackend.Infrastructure.Data;

public class Database
{
    public List<User> users { get; set; } = new();
    public List<Todo> todos { get; set; }= new();
}
using MiniBackend.Core.Enum;

namespace MiniBackend.Core.Entities;

public class User
{
    public Guid ID { get; set; } = Guid.NewGuid();
    public string name { get; set;}
    public string HashedPassWord { get; set; }
    public Role role { get; set; }
}
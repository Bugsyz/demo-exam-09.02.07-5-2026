namespace MolkombinatPolesie.Models;

public class User
{
    public int Id { get; set; }
    public string Login { get; set; } = "";
    public int RoleId { get; set; }
    public string RoleName { get; set; } = "";
    public bool IsBlocked { get; set; }
}

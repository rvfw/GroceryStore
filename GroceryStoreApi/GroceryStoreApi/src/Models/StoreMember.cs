namespace GroceryStoreApi.Models;

public enum StoreRole
{
    Admin,
    Manager,
    Accountant
}

public class StoreMember
{
    public int StoreId { get; set; }
    public int UserId { get; set; }
    public StoreRole Role { get; set; }
    public User User { get; set; } = null!;
}

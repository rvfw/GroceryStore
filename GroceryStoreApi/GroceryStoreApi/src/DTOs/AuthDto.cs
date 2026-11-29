using System.ComponentModel.DataAnnotations;
using GroceryStoreApi.Models;

namespace GroceryStoreApi.DTOs;

public class CredentialsRequest
{
    [Required, EmailAddress, MaxLength(320)]
    public string Email { get; init; } = string.Empty;

    [Required, MinLength(8)]
    public string Password { get; init; } = string.Empty;
}

public record UserDto(int Id, string Email);

public class AssignRoleRequest
{
    [Required, EmailAddress]
    public string Email { get; init; } = string.Empty;

    [Required]
    public StoreRole? Role { get; init; }
}

public class TransferOwnerRequest
{
    [Required, EmailAddress]
    public string Email { get; init; } = string.Empty;
}

public record StoreMemberDto(int UserId, string Email, string Role);

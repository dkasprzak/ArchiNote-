using ArchiNote.SharedKernel;

namespace ArchiNote.Domain.Users;

public static class UserErrors
{
    public static Error NotFound(Guid userId) => Error.NotFound(
        "Users.NotFound",
        $"The user with the Id = '{userId}' was not found");
    
    public static Error Unauthorized() => Error.Failure(
        "Users.Unauthorized",
        "You are not authorized to perform this action.");

    public static readonly Error NotFoundByEmail = Error.NotFound(
        "Users.NotFoundByEmail",
        "The user with the specified email was not found");

    public static readonly Error EmailNotUnique = Error.Conflict(
        "Users.EmailNotUnique",
        "The provided email is not unique");
    
    public static readonly Error InvalidEmailOrPassword = Error.Problem(
        "Users.InvalidEmailOrPassword",
        "Invalid email or password");
    
    public static Error NoCustomerAccess => Error.Forbidden(
        "User.NoCustomerAccess", 
        "You don't have customer access. Please use employee login.");

    public static Error NoEmployeeAccess => Error.Forbidden(
        "User.NoEmployeeAccess", 
        "You don't have employee access. Please use customer login.");

    public static Error OrganizationNotAccessible => Error.Forbidden(
        "User.OrganizationNotAccessible", 
        "You don't have access to the selected organization.");
}
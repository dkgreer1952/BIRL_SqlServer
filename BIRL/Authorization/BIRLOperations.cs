using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace BIRL.Authorization;

public static class BIRLOperations
{
    public static readonly OperationAuthorizationRequirement Create = new() { Name = Constants.CreateOperationName };
    public static readonly OperationAuthorizationRequirement Read = new() { Name = Constants.ReadOperationName };
    public static readonly OperationAuthorizationRequirement Update = new() { Name = Constants.UpdateOperationName };
    public static readonly OperationAuthorizationRequirement Delete = new() { Name = Constants.DeleteOperationName };
}

public class Constants
{
    public const string CreateOperationName = "Create";
    public const string ReadOperationName = "Read";
    public const string UpdateOperationName = "Update";
    public const string DeleteOperationName = "Delete";

    public const string AdministratorsRole = "Administrators";
    public const string ManagersRole = "Managers";
}

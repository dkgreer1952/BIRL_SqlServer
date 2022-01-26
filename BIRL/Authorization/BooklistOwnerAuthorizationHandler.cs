using Microsoft.AspNetCore.Authorization.Infrastructure;
using System.Threading.Tasks;

namespace BIRL.Authorization;

public class BooklistOwnerAuthorizationHandler : AuthorizationHandler<OperationAuthorizationRequirement, Lists>
{
    public BooklistOwnerAuthorizationHandler() : base()
    {
    }

    protected override Task
        HandleRequirementAsync(AuthorizationHandlerContext context,
                               OperationAuthorizationRequirement requirement,
                               Lists resource)
    {
        if (context.User == null || resource == null)
        {
            return Task.CompletedTask;
        }

        // If not asking for CRUD permission, return.

        if (requirement.Name != Constants.CreateOperationName &&
            requirement.Name != Constants.ReadOperationName &&
            requirement.Name != Constants.UpdateOperationName &&
            requirement.Name != Constants.DeleteOperationName)
        {
            return Task.CompletedTask;
        }

        if (resource.OwnerId == context.User.Identity.Name.ToUpper() || context.User.IsInRole(Constants.ManagersRole))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }


}

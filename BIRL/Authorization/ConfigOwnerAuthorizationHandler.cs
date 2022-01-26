using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace BIRL.Authorization;

public class ConfigOwnerAuthorizationHandler : AuthorizationHandler<OperationAuthorizationRequirement, Birlconfig>
{
    public ConfigOwnerAuthorizationHandler() : base()
    {
    }

    protected override Task
    HandleRequirementAsync(AuthorizationHandlerContext context,
                           OperationAuthorizationRequirement requirement,
                           Birlconfig resource)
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

        if (resource.OwnerId == context.User.Identity.Name.ToUpper())
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }

}

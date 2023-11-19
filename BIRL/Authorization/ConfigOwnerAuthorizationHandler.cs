using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace BIRL.Authorization;

public class ConfigOwnerAuthorizationHandler : AuthorizationHandler<OperationAuthorizationRequirement, Options>
{
    public ConfigOwnerAuthorizationHandler() : base()
    {
    }

    protected override Task
    HandleRequirementAsync(AuthorizationHandlerContext context,
                           OperationAuthorizationRequirement requirement,
                           Options resource)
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

        if (resource.OwnerId.Equals(context.User.Identity.Name, StringComparison.CurrentCultureIgnoreCase))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }

}

using System.Threading.Tasks;
using BIRL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace BIRL.Authorization
{
    public class AuthorOwnerAuthorizationHandler : AuthorizationHandler<OperationAuthorizationRequirement, Authors>
    {
        public AuthorOwnerAuthorizationHandler() : base()
        {
        }

        protected override Task
            HandleRequirementAsync(AuthorizationHandlerContext context,
                                   OperationAuthorizationRequirement requirement,
                                   Authors resource)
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
}

class ValidationHelper
{
    internal static readonly string[] OwnerIdMsg = ["OwnerId is required."];

    internal static async ValueTask<object> ValidateOwnerId(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next)
    {
        var OwnerId = context.GetArgument<string>(0).Trim();
        if (string.IsNullOrEmpty(OwnerId))
        {
            return Results.ValidationProblem(
                new Dictionary<string, string[]>
                {
                    {"OwnerId", OwnerIdMsg }
                });
        }

        return await next(context);
    }
}
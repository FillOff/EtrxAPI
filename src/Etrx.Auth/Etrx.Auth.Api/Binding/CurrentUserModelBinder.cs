using Etrx.Auth.Api.Extensions;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Etrx.Auth.Api.Binding;

public class CurrentUserModelBinder : IModelBinder
{
    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        var principal = bindingContext.HttpContext.User;

        if (principal.GetUserId() is { } userId && principal.GetSessionId() is { } sessionId)
        {
            bindingContext.Result = ModelBindingResult.Success(new CurrentUser(userId, sessionId));
        }
        else
        {
            bindingContext.ModelState.TryAddModelError(bindingContext.ModelName, "Authenticated user is required.");
            bindingContext.Result = ModelBindingResult.Failed();
        }

        return Task.CompletedTask;
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Etrx.Auth.Api.Binding;

[AttributeUsage(AttributeTargets.Parameter)]
public class FromCurrentUserAttribute : ModelBinderAttribute
{
    public FromCurrentUserAttribute()
        : base(typeof(CurrentUserModelBinder))
    {
        BindingSource = BindingSource.Special;
    }
}

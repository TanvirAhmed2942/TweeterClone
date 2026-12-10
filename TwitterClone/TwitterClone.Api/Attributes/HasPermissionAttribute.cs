using Microsoft.AspNetCore.Authorization;

namespace TwitterClone.Api.Attributes
{
    public class HasPermissionAttribute : AuthorizeAttribute
    {
        public HasPermissionAttribute(string permissionName)
        {
            Policy = permissionName;
        }
    }
}

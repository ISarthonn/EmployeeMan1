//namespace EmployeeMan_API.CustomPolicy
//{
//    public class SameUserOrAdminHandler : AuthorizationHandler<SameUserOrAdminRequirement, Employee>
//    {
//        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, SameUserOrAdminRequirement requirement, Employee employee)
//        {

//            var user = context.User;

//            if (context.User.IsInRole("Admin"))
//            {
//                context.Succeed(requirement);
//                return Task.CompletedTask;
//            }

//            var email = context.User.FindFirst(ClaimTypes.Email)?.Value;

//            if (!string.IsNullOrEmpty(email) && employee.Name.Equals(email, StringComparison.OrdinalIgnoreCase))
//            {
//                context.Succeed(requirement);
//            }
//           return Task.CompletedTask;
//        }
//    }
   
//}
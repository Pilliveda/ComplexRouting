using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System.Collections.Generic;

namespace Assignment2.ECommerceAdvancedRouting.Constraints
{
    public class CategoryConstraint : IRouteConstraint
    {
        private readonly List<string> _validCategories = new() { "electronics", "books", "clothing" };

        public bool Match(HttpContext httpContext, IRouter route, string routeKey,
                          RouteValueDictionary values, RouteDirection routeDirection)
        {
            if (values.TryGetValue(routeKey, out var value) && value is string category)
            {
                return _validCategories.Contains(category.ToLower());
            }
            return false;
        }
    }
}

using System.Text.RegularExpressions;
using Entities.DatabaseModels;

namespace Entities.Utilities
{
    public static class OrderSearch
    {
        public static IQueryable<Order> SearchBySlug(this IQueryable<Order> Orders, string slug)
        {
            if (string.IsNullOrWhiteSpace(slug)) return Orders.OrderByDescending(c => c.DateCreated).Take(50);
            var input = slug.Trim().ToLower();
            return Orders
            .Where(c => Regex.IsMatch(c.Slug, input, RegexOptions.IgnoreCase));
        }
        
    }
    
}


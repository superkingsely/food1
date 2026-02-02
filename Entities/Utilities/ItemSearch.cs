using System.Text.RegularExpressions;
using Entities.DatabaseModels;

namespace Entities.Utilities
{
    public static class ItemSearch
    {
        public static IQueryable<Item> SearchByName(this IQueryable<Item> items, string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return items;
            var input = name.Trim().ToLower();
            return items
            .Where(c => Regex.IsMatch(c.Name.ToLower(), input, RegexOptions.IgnoreCase));
        }
        public static IQueryable<ItemParent> SearchParentByName(this IQueryable<ItemParent> items, string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return items;
            var input = name.Trim().ToLower();
            return items
            .Where(c => Regex.IsMatch(c.Name.ToLower(), input, RegexOptions.IgnoreCase));
        }
        public static IQueryable<ItemPackage> SearchPackageByName(this IQueryable<ItemPackage> items, string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return items;
            var input = name.Trim().ToLower();
            return items
            //.Where(c => c.RestaurantId == restaurantId)
            .Where(c => Regex.IsMatch(c.Name.ToLower(), input, RegexOptions.IgnoreCase));
        }
    }
    
}


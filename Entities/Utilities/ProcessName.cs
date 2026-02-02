namespace Entities.Utilities
{
    public static class NameProcessor
    {
        public static string ReduceNameByOneWord(string Name)
        {
            if (string.IsNullOrWhiteSpace(Name)) return Name;

            var words = Name.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            // If only 1 word or less, return as is
            if (words.Length <= 1) return Name;

            // Remove the last word (reduce by 1)
            if (words.Length > 1 && Name.Contains('('))
            {
                var reducedWords = words.Take(words.Length - 1);
                return string.Join(" ", reducedWords);
            }

            return Name;
        }
    }   
}
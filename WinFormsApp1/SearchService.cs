// File: SearchService.cs
// Provides search logic: prefix matching and sorting results.

using System;
using System.Collections.Generic;
using System.Linq;

namespace TuDienN
{
    public class SearchService
    {
        // Returns words whose Word starts with prefix (case-insensitive).
        // Limits results to maxResults.
        public List<WordItem> GetPrefixMatches(List<WordItem> dictionary, string prefix, int maxResults = 50)
        {
            var result = new List<WordItem>();
            if (dictionary == null || string.IsNullOrEmpty(prefix)) return result;

            prefix = prefix.Trim();
            try
            {
                var matches = dictionary
                    .Where(w => !string.IsNullOrWhiteSpace(w.Word) &&
                                w.Word.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                    .OrderBy(w => w.Word, StringComparer.OrdinalIgnoreCase)
                    .Take(maxResults)
                    .ToList();
                return matches;
            }
            catch (Exception)
            {
                // In case of unexpected error, return empty list (fail gracefully)
                return new List<WordItem>();
            }
        }
    }
}
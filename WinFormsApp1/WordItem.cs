// File: WordItem.cs
// Represents a dictionary entry. Contains the main word, Vietnamese meaning, IPA, synonyms and antonyms.

using System.Collections.Generic;
using System.Linq;

namespace TuDienN
{
    public class WordItem
    {
        // English word
        public string Word { get; set; }

        // Vietnamese meaning (possibly multi-part)
        public string Vietnamese { get; set; }

        // IPA string including slashes e.g. /əˈbæn.dən/
        public string IPA { get; set; }

        // Synonyms stored as list of words/phrases
        public List<string> Synonyms { get; set; } = new List<string>();

        // Antonyms stored as list of words/phrases
        public List<string> Antonyms { get; set; } = new List<string>();

        public override string ToString()
        {
            return Word ?? base.ToString();
        }

        // Returns a textual summary for display in meaning panel
        public string GetFullDescription()
        {
            var ipa = string.IsNullOrWhiteSpace(IPA) ? "" : IPA + "\n";
            var viet = string.IsNullOrWhiteSpace(Vietnamese) ? "(No meaning available)" : Vietnamese;
            return $"{Word}\n{ipa}\n{viet}";
        }

        // For safe lookup of synonyms/antonyms as joined strings
        public string SynonymsText => string.Join(", ", Synonyms.Where(s => !string.IsNullOrWhiteSpace(s)));
        public string AntonymsText => string.Join(", ", Antonyms.Where(s => !string.IsNullOrWhiteSpace(s)));
    }
}
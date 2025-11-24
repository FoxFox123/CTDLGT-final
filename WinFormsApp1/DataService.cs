// File: DataService.cs
// Responsible for loading and parsing the dictionary file at startup.
// Parses lines of the format:
// [word] - [Vietnamese meaning] - /IPA/ - [synonyms] - [antonyms]
// Fields may be missing; parsing is robust and tolerant of malformed lines.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace TuDienN
{
    // Simple data loader for the dictionary file.
    // Expected per-line format: Word - Vietnamese - IPA - Synonyms - Antonyms
    public class DataService
    {
        public List<WordItem> LoadDictionary(string path)
        {
            var result = new List<WordItem>();
            if (string.IsNullOrWhiteSpace(path)) return result;
            try
            {
                if (!File.Exists(path)) return result;

                var lines = File.ReadAllLines(path);
                foreach (var raw in lines)
                {
                    var line = (raw ?? "").Trim();
                    if (string.IsNullOrEmpty(line)) continue;
                    if (line.StartsWith("#")) continue; // allow comments

                    // Split by hyphen separators tolerant to spaces: " - " or "-"
                    var parts = Regex.Split(line, @"\s*-\s*");

                    var word = parts.ElementAtOrDefault(0)?.Trim() ?? "";
                    if (string.IsNullOrEmpty(word)) continue;

                    var ipa = parts.ElementAtOrDefault(2)?.Trim() ?? "";
                    var viet = parts.ElementAtOrDefault(1)?.Trim() ?? "";
                    var synRaw = parts.ElementAtOrDefault(3) ?? "";
                    var antRaw = parts.ElementAtOrDefault(4) ?? "";

                    var item = new WordItem
                    {
                        Word = word,
                        IPA = ipa,
                        Vietnamese = viet,
                        Synonyms = Utils.SplitByCommaOrSemicolon(synRaw),
                        Antonyms = Utils.SplitByCommaOrSemicolon(antRaw)
                    };

                    result.Add(item);
                }
            }
            catch (Exception)
            {
                throw;
            }
            return result;
        }
    }
}
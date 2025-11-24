// File: Utils.cs
// Utility helpers used across the application.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace TuDienN
{
    public static class Utils
    {
        // Splits a comma or semicolon separated list into trimmed items
        public static List<string> SplitByCommaOrSemicolon(string input)
        {
            var result = new List<string>();
            if (string.IsNullOrWhiteSpace(input)) return result;

            // Replace multiple separators with a comma, then split
            var parts = Regex.Split(input, @"[,;]+");
            foreach (var p in parts)
            {
                var t = (p ?? "").Trim();
                if (!string.IsNullOrEmpty(t))
                {
                    result.Add(t);
                }
            }
            return result;
        }
    }
}
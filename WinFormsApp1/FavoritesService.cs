// File: FavoritesService.cs
// Manages persistence of favorites in Favorites.txt in the executable folder.
// Ensures no duplicates. File format: one word per line.

using System;
using System.Collections.Generic;
using System.IO;

namespace TuDienN
{
    public class FavoritesService
    {
        private readonly string favoritesPath;

        public FavoritesService()
        {
            // Save favorites in the same folder as the EXE
            var exeFolder = AppDomain.CurrentDomain.BaseDirectory;
            favoritesPath = Path.Combine(exeFolder, "Favorites.txt");
        }

        // Load favorites (returns an ordered unique list)
        public List<string> LoadFavorites()
        {
            try
            {
                if (!File.Exists(favoritesPath)) return new List<string>();
                var lines = File.ReadAllLines(favoritesPath);
                var result = new List<string>();
                var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var l in lines)
                {
                    var w = (l ?? "").Trim();
                    if (string.IsNullOrWhiteSpace(w)) continue;
                    if (seen.Contains(w)) continue;
                    seen.Add(w);
                    result.Add(w);
                }
                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        // Add favorite (returns true if added, false if already existed)
        public bool AddFavorite(string word)
        {
            if (string.IsNullOrWhiteSpace(word)) return false;
            var list = LoadFavorites();
            if (list.Exists(w => string.Equals(w, word, StringComparison.OrdinalIgnoreCase)))
            {
                return false;
            }
            list.Add(word);
            SaveList(list);
            return true;
        }

        // Remove favorite (returns true if removed)
        public bool RemoveFavorite(string word)
        {
            if (string.IsNullOrWhiteSpace(word)) return false;
            var list = LoadFavorites();
            var removed = list.RemoveAll(w => string.Equals(w, word, StringComparison.OrdinalIgnoreCase)) > 0;
            if (removed) SaveList(list);
            return removed;
        }

        // Overwrite favorites file with provided list
        private void SaveList(List<string> list)
        {
            try
            {
                File.WriteAllLines(favoritesPath, list);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
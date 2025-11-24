// File: Form1.cs
// Main form logic. Handles UI events and coordinates services.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace TuDienN
{
    public partial class Form1 : Form
    {
        // In-memory dictionary entries
        private List<WordItem> dictionary = new List<WordItem>();

        // Services
        private readonly DataService dataService;
        private readonly SearchService searchService;
        private readonly FavoritesService favoritesService;
        private readonly UIController uiController;

        // Path to dictionary (use the actual folder where your List.txt is located)
        private readonly string DictionaryPath = @"C:\Users\Admin\Downloads\CTDLGT.END\WinFormsApp1\List.txt";

        public Form1()
        {
            InitializeComponent();

            dataService = new DataService();
            searchService = new SearchService();
            favoritesService = new FavoritesService();
            uiController = new UIController(this);

            // Wire events that aren't wired in Designer (safety)
            // Ensure txtSearch.TextChanged is subscribed to the logic handler
            txtSearch.TextChanged += TxtSearch_TextChanged;

            lstSuggestions.SelectedIndexChanged += LstSuggestions_SelectedIndexChanged;
            btnDN.Click += BtnDN_Click;
            btnTN.Click += BtnTN_Click;
            btnFavorite.Click += BtnFavorite_Click;
            lstFavorites.DoubleClick += LstFavorites_DoubleClick;
            btnDeleteFavorite.Click += BtnDeleteFavorite_Click;
            this.Load += Form1_Load;
        }

        // On form load: load dictionary and favorites
        private void Form1_Load(object? sender, EventArgs e)
        {
            try
            {
                dictionary = dataService.LoadDictionary(DictionaryPath);

                if (dictionary == null || dictionary.Count == 0)
                {
                    // Informative hint for why suggestions are empty at runtime
                    MessageBox.Show($"Dictionary not loaded or empty.\nExpected file: {DictionaryPath}", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                // Populate suggestions with initial empty list
                uiController.UpdateSuggestions(new List<WordItem>());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading dictionary: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            // Load favorites
            try
            {
                var favs = favoritesService.LoadFavorites();
                uiController.PopulateFavorites(favs);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading favorites: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Live prefix suggestions
        private void TxtSearch_TextChanged(object? sender, EventArgs e)
        {
            var prefix = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(prefix))
            {
                uiController.UpdateSuggestions(new List<WordItem>());
                return;
            }

            var matches = searchService.GetPrefixMatches(dictionary, prefix, 100);
            uiController.UpdateSuggestions(matches);
        }

        // Full search when pressing Search button: looks for exact first, otherwise does prefix matches
        private void BtnSearch_Click(object? sender, EventArgs e)
        {
            var q = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(q))
            {
                MessageBox.Show("Please type a word to search.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var exact = dictionary.FirstOrDefault(w => string.Equals(w.Word, q, StringComparison.OrdinalIgnoreCase));
            if (exact != null)
            {
                uiController.DisplayWord(exact);
                // Highlight selection in suggestions
                uiController.SelectSuggestion(exact);
                return;
            }

            var matches = searchService.GetPrefixMatches(dictionary, q, 100);
            if (matches.Count == 0)
            {
                MessageBox.Show("No matches found.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            uiController.UpdateSuggestions(matches);
        }

        // When a suggestion is selected, display its meaning
        private void LstSuggestions_SelectedIndexChanged(object? sender, EventArgs e)
        {
            var item = uiController.GetSelectedSuggestion();
            if (item != null)
            {
                uiController.DisplayWord(item);
            }
        }

        // Show synonyms
        private void BtnDN_Click(object? sender, EventArgs e)
        {
            var item = uiController.GetCurrentDisplayedWord();
            if (item == null)
            {
                MessageBox.Show("No word selected to show synonyms.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            uiController.ShowSynonyms(item);
        }

        // Show antonyms
        private void BtnTN_Click(object? sender, EventArgs e)
        {
            var item = uiController.GetCurrentDisplayedWord();
            if (item == null)
            {
                MessageBox.Show("No word selected to show antonyms.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            uiController.ShowAntonyms(item);
        }

        // Add selected word to favorites
        private void BtnFavorite_Click(object? sender, EventArgs e)
        {
            var item = uiController.GetCurrentDisplayedWord();
            if (item == null)
            {
                MessageBox.Show("No word selected to add to favorites.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                var added = favoritesService.AddFavorite(item.Word);
                if (!added)
                {
                    MessageBox.Show("Word already in favorites.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                uiController.PopulateFavorites(favoritesService.LoadFavorites());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to add favorite: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Double-click favorite: display meaning immediately
        private void LstFavorites_DoubleClick(object? sender, EventArgs e)
        {
            var word = uiController.GetSelectedFavoriteWord();
            if (string.IsNullOrEmpty(word)) return;

            var item = dictionary.FirstOrDefault(w => string.Equals(w.Word, word, StringComparison.OrdinalIgnoreCase));
            if (item != null)
            {
                uiController.DisplayWord(item);
                // Also select it in suggestions if present
                uiController.SelectSuggestion(item);
            }
            else
            {
                MessageBox.Show("Word not found in dictionary.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Delete favorite button
        private void BtnDeleteFavorite_Click(object? sender, EventArgs e)
        {
            var word = uiController.GetSelectedFavoriteWord();
            if (string.IsNullOrEmpty(word))
            {
                MessageBox.Show("Please select a favorite to delete.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show($"Delete '{word}' from favorites?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result != DialogResult.Yes) return;

            try
            {
                favoritesService.RemoveFavorite(word);
                uiController.PopulateFavorites(favoritesService.LoadFavorites());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to remove favorite: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDN_Click_1(object? sender, EventArgs e)
        {

        }

        private void txtSearch_TextChanged_1(object? sender, EventArgs e)
        {

        }
    }
}
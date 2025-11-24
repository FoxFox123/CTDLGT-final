// File: UIController.cs
// Helper class for updating the UI from the Form code. Keeps UI-related code separate from logic.

using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace TuDienN
{
    public class UIController
    {
        private readonly Form1 form;

        // Keep track of currently displayed WordItem
        private WordItem currentDisplayed;

        public UIController(Form1 form)
        {
            this.form = form;
        }

        // Helper: find a control by name (search children) and cast to T
        private T GetControl<T>(string name) where T : Control
        {
            var ctr = form.Controls.Find(name, true).OfType<T>().FirstOrDefault();
            return ctr;
        }

        private ListBox Suggestions => GetControl<ListBox>("lstSuggestions");
        private RichTextBox MeaningBox => GetControl<RichTextBox>("rtbMeaning");
        private TextBox SynonymsBox => GetControl<TextBox>("txtSynonyms");
        private TextBox AntonymsBox => GetControl<TextBox>("txtAntonyms");
        private ListBox FavoritesBox => GetControl<ListBox>("lstFavorites");

        // Update suggestion listbox with provided items
        public void UpdateSuggestions(List<WordItem> items)
        {
            var lst = Suggestions;
            if (lst == null) return;

            lst.BeginUpdate();
            lst.Items.Clear();
            if (items != null)
            {
                foreach (var it in items)
                {
                    // Show word and a short excerpt (word only displayed)
                    lst.Items.Add(it);
                }
            }
            lst.EndUpdate();
        }

        // Return the WordItem selected in suggestions
        public WordItem GetSelectedSuggestion()
        {
            var lst = Suggestions;
            return lst?.SelectedItem as WordItem;
        }

        // Select the matching suggestion in the list (if present)
        public void SelectSuggestion(WordItem item)
        {
            if (item == null) return;
            var lst = Suggestions;
            if (lst == null) return;

            for (int i = 0; i < lst.Items.Count; i++)
            {
                var it = lst.Items[i] as WordItem;
                if (it != null && string.Equals(it.Word, item.Word, System.StringComparison.OrdinalIgnoreCase))
                {
                    lst.SelectedIndex = i;
                    return;
                }
            }
        }

        // Display a WordItem in the meaning panel and store currentDisplayed
        public void DisplayWord(WordItem item)
        {
            currentDisplayed = item;

            var rtb = MeaningBox;
            var synBox = SynonymsBox;
            var antBox = AntonymsBox;

            if (rtb == null || synBox == null || antBox == null) return;

            if (item == null)
            {
                rtb.Text = "";
                synBox.Text = "";
                antBox.Text = "";
                return;
            }

            var lines = new List<string> { item.Word };
            if (!string.IsNullOrWhiteSpace(item.IPA)) lines.Add(item.IPA);
            if (!string.IsNullOrWhiteSpace(item.Vietnamese))
            {
                lines.Add("");
                lines.Add(item.Vietnamese);
            }
            rtb.Text = string.Join("\n", lines);
            synBox.Text = "";
            antBox.Text = "";
        }

        // Returns the currently displayed WordItem (may be null)
        public WordItem GetCurrentDisplayedWord()
        {
            return currentDisplayed;
        }

        // Show synonyms in synonyms textbox
        public void ShowSynonyms(WordItem item)
        {
            var synBox = SynonymsBox;
            if (synBox == null) return;
            synBox.Text = item?.SynonymsText ?? "";
        }

        // Show antonyms in antonyms textbox
        public void ShowAntonyms(WordItem item)
        {
            var antBox = AntonymsBox;
            if (antBox == null) return;
            antBox.Text = item?.AntonymsText ?? "";
        }

        // Populate favorites listbox with string list
        public void PopulateFavorites(List<string> favorites)
        {
            var lst = FavoritesBox;
            if (lst == null) return;

            lst.BeginUpdate();
            lst.Items.Clear();
            if (favorites != null)
            {
                foreach (var f in favorites)
                {
                    lst.Items.Add(f);
                }
            }
            lst.EndUpdate();
        }

        // Get selected favorite word
        public string GetSelectedFavoriteWord()
        {
            var lst = FavoritesBox;
            return lst?.SelectedItem as string;
        }
    }
}
// File: Form1.Designer.cs
// Designer code: creates UI controls and layout. Do not modify event wiring here if adding more handlers at runtime.

using System.Drawing;
using System.Windows.Forms;

namespace TuDienN
{
    partial class Form1
    {
        /// <summary>
        /// Designer variables
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private TextBox txtSearch;
        private ListBox lstSuggestions;
        private RichTextBox rtbMeaning;
        private Button btnDN;
        private Button btnTN;
        private TextBox txtSynonyms;
        private TextBox txtAntonyms;
        private Button btnFavorite;
        private ListBox lstFavorites;
        private Button btnDeleteFavorite;
        private Label lblSearch;
        private Label lblMeaning;
        private Label lblFavorites;

        /// <summary>
        /// Dispose resources
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        /// <summary>
        /// Initialize UI controls and layout
        /// </summary>
        private void InitializeComponent()
        {
            txtSearch = new TextBox();
            lstSuggestions = new ListBox();
            rtbMeaning = new RichTextBox();
            btnDN = new Button();
            btnTN = new Button();
            txtSynonyms = new TextBox();
            txtAntonyms = new TextBox();
            btnFavorite = new Button();
            lstFavorites = new ListBox();
            btnDeleteFavorite = new Button();
            lblSearch = new Label();
            lblMeaning = new Label();
            lblFavorites = new Label();
            SuspendLayout();
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(15, 34);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(157, 27);
            txtSearch.TabIndex = 1;
            // (TextChanged subscription moved to Form1 constructor)
            // 
            // lstSuggestions
            // 
            lstSuggestions.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            lstSuggestions.BackColor = SystemColors.Window;
            lstSuggestions.Location = new Point(15, 70);
            lstSuggestions.Name = "lstSuggestions";
            lstSuggestions.Size = new Size(157, 364);
            lstSuggestions.TabIndex = 3;
            // 
            // rtbMeaning
            // 
            rtbMeaning.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            rtbMeaning.BackColor = Color.White;
            rtbMeaning.Location = new Point(182, 69);
            rtbMeaning.Name = "rtbMeaning";
            rtbMeaning.ReadOnly = true;
            rtbMeaning.Size = new Size(262, 320);
            rtbMeaning.TabIndex = 5;
            rtbMeaning.Text = "";
            // 
            // btnDN
            // 
            btnDN.Location = new Point(457, 67);
            btnDN.Name = "btnDN";
            btnDN.Size = new Size(113, 30);
            btnDN.TabIndex = 6;
            btnDN.Text = "Đồng  Nghĩa";
            btnDN.UseVisualStyleBackColor = true;
            // 
            // btnTN
            // 
            btnTN.Location = new Point(457, 122);
            btnTN.Name = "btnTN";
            btnTN.Size = new Size(113, 30);
            btnTN.TabIndex = 8;
            btnTN.Text = "Trái nghĩa";
            btnTN.UseVisualStyleBackColor = true;
            // 
            // txtSynonyms
            // 
            txtSynonyms.BackColor = Color.White;
            txtSynonyms.Location = new Point(576, 70);
            txtSynonyms.Name = "txtSynonyms";
            txtSynonyms.ReadOnly = true;
            txtSynonyms.Size = new Size(167, 27);
            txtSynonyms.TabIndex = 7;
            // 
            // txtAntonyms
            // 
            txtAntonyms.BackColor = Color.White;
            txtAntonyms.Location = new Point(576, 119);
            txtAntonyms.Name = "txtAntonyms";
            txtAntonyms.ReadOnly = true;
            txtAntonyms.Size = new Size(167, 27);
            txtAntonyms.TabIndex = 9;
            // 
            // btnFavorite
            // 
            btnFavorite.Location = new Point(324, 404);
            btnFavorite.Name = "btnFavorite";
            btnFavorite.Size = new Size(120, 30);
            btnFavorite.TabIndex = 10;
            btnFavorite.Text = "Yêu thích";
            btnFavorite.UseVisualStyleBackColor = true;
            // 
            // lstFavorites
            // 
            lstFavorites.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lstFavorites.Location = new Point(457, 205);
            lstFavorites.Name = "lstFavorites";
            lstFavorites.Size = new Size(200, 184);
            lstFavorites.TabIndex = 12;
            // 
            // btnDeleteFavorite
            // 
            btnDeleteFavorite.Location = new Point(663, 205);
            btnDeleteFavorite.Name = "btnDeleteFavorite";
            btnDeleteFavorite.Size = new Size(80, 30);
            btnDeleteFavorite.TabIndex = 13;
            btnDeleteFavorite.Text = "Xóa từ";
            btnDeleteFavorite.UseVisualStyleBackColor = true;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(12, 14);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(107, 20);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Điền từ cần tra";
            // 
            // lblMeaning
            // 
            lblMeaning.AutoSize = true;
            lblMeaning.Location = new Point(182, 43);
            lblMeaning.Name = "lblMeaning";
            lblMeaning.Size = new Size(94, 20);
            lblMeaning.TabIndex = 4;
            lblMeaning.Text = "Nghĩa của từ";
            // 
            // lblFavorites
            // 
            lblFavorites.AutoSize = true;
            lblFavorites.Location = new Point(457, 182);
            lblFavorites.Name = "lblFavorites";
            lblFavorites.Size = new Size(184, 20);
            lblFavorites.TabIndex = 11;
            lblFavorites.Text = "Danh sách các từ yêu thích";
            // 
            // Form1
            // 
            ClientSize = new Size(766, 520);
            Controls.Add(lblSearch);
            Controls.Add(txtSearch);
            Controls.Add(lstSuggestions);
            Controls.Add(lblMeaning);
            Controls.Add(rtbMeaning);
            Controls.Add(btnDN);
            Controls.Add(txtSynonyms);
            Controls.Add(btnTN);
            Controls.Add(txtAntonyms);
            Controls.Add(btnFavorite);
            Controls.Add(lblFavorites);
            Controls.Add(lstFavorites);
            Controls.Add(btnDeleteFavorite);
            Name = "Form1";
            Text = "Từ điển N";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VALIAO_IT202NS_ASSIGNMENT2_MIDTERM
{
    public partial class NotesForm : Form
    {
        public NotesForm()
        {
            InitializeComponent();
        }
        private List<NoteEntry> savedNotes = new List<NoteEntry>();
        private class NoteEntry
        {
            public string Title { get; set; }
            public string Body { get; set; }
            public DateTime Saved { get; set; }
        }

        private void NotesForm_Load(object sender, EventArgs e)
        {

        }

        private void SaveNote()
        {
            try
            {
                string title = txtTitle.Text.Trim();
                string body = rtbNotes.Text.Trim();

                if (string.IsNullOrEmpty(title))
                {
                    MessageBox.Show(
                        "Please enter a note title.",
                        "Validation Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtTitle.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(body))
                {
                    MessageBox.Show(
                        "Note content cannot be empty.",
                        "Validation Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    rtbNotes.Focus();
                    return;
                }

                NoteEntry note = new NoteEntry
                {
                    Title = title,
                    Body = body,
                    Saved = DateTime.Now
                };
                savedNotes.Insert(0, note);
                string listEntry = string.Format("[{0}] {1}",
                    DateTime.Now.ToString("MM/dd HH:mm"), title);
                lstSavedNotes.Items.Insert(0, listEntry);
                MessageBox.Show("Note saved successfully!", "Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving note: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSelectedNote(object sender, EventArgs e)
        {
            int idx = lstSavedNotes.SelectedIndex;
            if (idx < 0 || idx >= savedNotes.Count) return;

            NoteEntry note = savedNotes[idx];
            txtTitle.Text = note.Title;
            rtbNotes.Text = note.Body;
        }

        private void ClearEditor()
        {
            txtTitle.Clear();
            rtbNotes.Clear();
            lstSavedNotes.ClearSelected();
            txtTitle.Focus();
        }

        private void NewNote()
        {
            if (!string.IsNullOrWhiteSpace(rtbNotes.Text))
            {
                DialogResult result = MessageBox.Show(
                    "Discard unsaved content and start a new note?",
                    "New Note",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes) return;
            }
            ClearEditor();
        }
        private void DeleteNote()
        {
            int idx = lstSavedNotes.SelectedIndex;

            if (idx == -1)
            {
                MessageBox.Show("Please select a note to delete.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this note?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    savedNotes.RemoveAt(idx);

                    lstSavedNotes.Items.RemoveAt(idx);

                    ClearEditor();

                    MessageBox.Show("Note deleted successfully.", "Deleted",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting note: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void rtbNotes_TextChanged(object sender, EventArgs e)
        {
            lblCharCount.Text = rtbNotes.TextLength + " character(s)";
        }
        private void lstSavedNotes_SelectedIndexChanged(object sender, EventArgs e)
        {
            lstSavedNotes.SelectedIndexChanged += LoadSelectedNote;
        }

        private void btnSaveNote_Click(object sender, EventArgs e)
        {
            SaveNote();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            NewNote();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearEditor();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DeleteNote();
        }
    }
}

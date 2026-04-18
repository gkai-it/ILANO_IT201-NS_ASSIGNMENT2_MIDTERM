using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ILANO_IT201_NS_ASSIGNMENT2_MIDTERM
{
    public partial class NotesJournalForm : Form
    {
        private string notesDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "ProductivityTracker");

        public NotesJournalForm()
        {
            InitializeComponent();
            CreateNotesDirectory();
        }

        private void CreateNotesDirectory()
        {
            try
            {
                if (!Directory.Exists(notesDirectory))
                {
                    Directory.CreateDirectory(notesDirectory);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating notes directory: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void saveNoteButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(notesTextBox.Text.Trim()))
                {
                    MessageBox.Show("Please enter some notes before saving.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string fileName = Path.Combine(notesDirectory, $"Note_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.txt");
                File.WriteAllText(fileName, notesTextBox.Text);
                MessageBox.Show($"Note saved successfully!\n\nLocation: {fileName}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                notesTextBox.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving note: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            notesTextBox.Clear();
        }
    }
}

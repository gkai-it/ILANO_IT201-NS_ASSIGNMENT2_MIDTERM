namespace ILANO_IT201_NS_ASSIGNMENT2_MIDTERM
{
    partial class NotesJournalForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.notesTextBox = new System.Windows.Forms.RichTextBox();
            this.saveNoteButton = new System.Windows.Forms.Button();
            this.clearButton = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // label1
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(120, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Notes / Journal";

            // notesTextBox
            this.notesTextBox.Location = new System.Drawing.Point(15, 35);
            this.notesTextBox.Name = "notesTextBox";
            this.notesTextBox.Size = new System.Drawing.Size(550, 350);
            this.notesTextBox.TabIndex = 1;
            this.notesTextBox.Text = "";

            // saveNoteButton
            this.saveNoteButton.Location = new System.Drawing.Point(15, 395);
            this.saveNoteButton.Name = "saveNoteButton";
            this.saveNoteButton.Size = new System.Drawing.Size(100, 30);
            this.saveNoteButton.TabIndex = 2;
            this.saveNoteButton.Text = "Save Note";
            this.saveNoteButton.UseVisualStyleBackColor = true;
            this.saveNoteButton.Click += new System.EventHandler(this.saveNoteButton_Click);

            // clearButton
            this.clearButton.Location = new System.Drawing.Point(125, 395);
            this.clearButton.Name = "clearButton";
            this.clearButton.Size = new System.Drawing.Size(100, 30);
            this.clearButton.TabIndex = 3;
            this.clearButton.Text = "Clear";
            this.clearButton.UseVisualStyleBackColor = true;
            this.clearButton.Click += new System.EventHandler(this.clearButton_Click);

            // NotesJournalForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(580, 440);
            this.Controls.Add(this.clearButton);
            this.Controls.Add(this.saveNoteButton);
            this.Controls.Add(this.notesTextBox);
            this.Controls.Add(this.label1);
            this.Name = "NotesJournalForm";
            this.Text = "Notes / Journal";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RichTextBox notesTextBox;
        private System.Windows.Forms.Button saveNoteButton;
        private System.Windows.Forms.Button clearButton;
    }
}

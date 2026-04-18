namespace ILANO_IT201_NS_ASSIGNMENT2_MIDTERM
{
    partial class HabitTrackerForm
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
            this.habitNameTextBox = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.addHabitButton = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.habitsListBox = new System.Windows.Forms.ListBox();
            this.markDoneButton = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.completedHabitsListBox = new System.Windows.Forms.ListBox();
            this.clearAllButton = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // label1
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(128, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Habit Tracker";

            // habitNameTextBox
            this.habitNameTextBox.Location = new System.Drawing.Point(15, 45);
            this.habitNameTextBox.Name = "habitNameTextBox";
            this.habitNameTextBox.Size = new System.Drawing.Size(280, 20);
            this.habitNameTextBox.TabIndex = 1;

            // label2
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 28);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Habit Name:";

            // addHabitButton
            this.addHabitButton.Location = new System.Drawing.Point(305, 45);
            this.addHabitButton.Name = "addHabitButton";
            this.addHabitButton.Size = new System.Drawing.Size(75, 23);
            this.addHabitButton.TabIndex = 3;
            this.addHabitButton.Text = "Add Habit";
            this.addHabitButton.UseVisualStyleBackColor = true;
            this.addHabitButton.Click += new System.EventHandler(this.addHabitButton_Click);

            // label3
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 75);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(66, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Your Habits:";

            // habitsListBox
            this.habitsListBox.FormattingEnabled = true;
            this.habitsListBox.Location = new System.Drawing.Point(15, 95);
            this.habitsListBox.Name = "habitsListBox";
            this.habitsListBox.Size = new System.Drawing.Size(365, 95);
            this.habitsListBox.TabIndex = 5;

            // markDoneButton
            this.markDoneButton.Location = new System.Drawing.Point(15, 200);
            this.markDoneButton.Name = "markDoneButton";
            this.markDoneButton.Size = new System.Drawing.Size(100, 23);
            this.markDoneButton.TabIndex = 6;
            this.markDoneButton.Text = "Mark as Done";
            this.markDoneButton.UseVisualStyleBackColor = true;
            this.markDoneButton.Click += new System.EventHandler(this.markDoneButton_Click);

            // label4
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 235);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(116, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "Completed Habits:";

            // completedHabitsListBox
            this.completedHabitsListBox.FormattingEnabled = true;
            this.completedHabitsListBox.Location = new System.Drawing.Point(15, 255);
            this.completedHabitsListBox.Name = "completedHabitsListBox";
            this.completedHabitsListBox.Size = new System.Drawing.Size(365, 82);
            this.completedHabitsListBox.TabIndex = 8;

            // clearAllButton
            this.clearAllButton.Location = new System.Drawing.Point(120, 200);
            this.clearAllButton.Name = "clearAllButton";
            this.clearAllButton.Size = new System.Drawing.Size(75, 23);
            this.clearAllButton.TabIndex = 9;
            this.clearAllButton.Text = "Clear All";
            this.clearAllButton.UseVisualStyleBackColor = true;
            this.clearAllButton.Click += new System.EventHandler(this.clearAllButton_Click);

            // HabitTrackerForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 350);
            this.Controls.Add(this.clearAllButton);
            this.Controls.Add(this.completedHabitsListBox);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.markDoneButton);
            this.Controls.Add(this.habitsListBox);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.addHabitButton);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.habitNameTextBox);
            this.Controls.Add(this.label1);
            this.Name = "HabitTrackerForm";
            this.Text = "Habit Tracker";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox habitNameTextBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button addHabitButton;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ListBox habitsListBox;
        private System.Windows.Forms.Button markDoneButton;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ListBox completedHabitsListBox;
        private System.Windows.Forms.Button clearAllButton;
    }
}

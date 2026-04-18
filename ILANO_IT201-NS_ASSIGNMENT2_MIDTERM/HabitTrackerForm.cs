using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ILANO_IT201_NS_ASSIGNMENT2_MIDTERM
{
    public partial class HabitTrackerForm : Form
    {
        public HabitTrackerForm()
        {
            InitializeComponent();
        }

        private void addHabitButton_Click(object sender, EventArgs e)
        {
            try
            {
                string habitName = habitNameTextBox.Text.Trim();

                if (string.IsNullOrEmpty(habitName))
                {
                    MessageBox.Show("Please enter a habit name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                habitsListBox.Items.Add(habitName);
                habitNameTextBox.Clear();
                habitNameTextBox.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding habit: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void markDoneButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (habitsListBox.SelectedIndex >= 0)
                {
                    string habit = habitsListBox.SelectedItem.ToString();
                    habitsListBox.Items.RemoveAt(habitsListBox.SelectedIndex);
                    completedHabitsListBox.Items.Add($"✓ {habit}");
                }
                else
                {
                    MessageBox.Show("Please select a habit to mark as done.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error marking habit: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void clearAllButton_Click(object sender, EventArgs e)
        {
            habitsListBox.Items.Clear();
            completedHabitsListBox.Items.Clear();
            habitNameTextBox.Clear();
        }
    }
}

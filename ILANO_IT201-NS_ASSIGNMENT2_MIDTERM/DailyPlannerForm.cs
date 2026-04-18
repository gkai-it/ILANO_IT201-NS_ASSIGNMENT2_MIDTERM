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
    public partial class DailyPlannerForm : Form
    {
        public DailyPlannerForm()
        {
            InitializeComponent();
        }

        private void addTaskButton_Click(object sender, EventArgs e)
        {
            try
            {
                string taskName = taskNameTextBox.Text.Trim();
                string priority = priorityComboBox.SelectedItem?.ToString();

                if (string.IsNullOrEmpty(taskName))
                {
                    MessageBox.Show("Please enter a task name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(priority))
                {
                    MessageBox.Show("Please select a priority level.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string taskItem = $"{taskName} [{priority}]";
                tasksListBox.Items.Add(taskItem);

                taskNameTextBox.Clear();
                priorityComboBox.SelectedIndex = -1;
                taskNameTextBox.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding task: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (tasksListBox.SelectedIndex >= 0)
                {
                    tasksListBox.Items.RemoveAt(tasksListBox.SelectedIndex);
                }
                else
                {
                    MessageBox.Show("Please select a task to remove.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error removing task: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void clearAllButton_Click(object sender, EventArgs e)
        {
            tasksListBox.Items.Clear();
            taskNameTextBox.Clear();
            priorityComboBox.SelectedIndex = -1;
        }
    }
}

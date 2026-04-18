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
    public partial class FocusTimerForm : Form
    {
        private Timer countdownTimer;
        private int totalSeconds = 0;
        private int remainingSeconds = 0;
        private bool isRunning = false;

        public FocusTimerForm()
        {
            InitializeComponent();
            countdownTimer = new Timer();
            countdownTimer.Interval = 1000; // 1 second
            countdownTimer.Tick += CountdownTimer_Tick;
        }

        private void startButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (isRunning)
                {
                    MessageBox.Show("Timer is already running.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (!int.TryParse(minutesTextBox.Text.Trim(), out int minutes) || minutes <= 0)
                {
                    MessageBox.Show("Please enter a valid number of minutes (must be greater than 0).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                totalSeconds = minutes * 60;
                remainingSeconds = totalSeconds;
                isRunning = true;
                minutesTextBox.ReadOnly = true;
                startButton.Enabled = false;
                stopButton.Enabled = true;
                countdownTimer.Start();
                UpdateDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error starting timer: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void stopButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isRunning)
                {
                    MessageBox.Show("Timer is not running.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                countdownTimer.Stop();
                isRunning = false;
                minutesTextBox.ReadOnly = false;
                startButton.Enabled = true;
                stopButton.Enabled = false;
                totalSeconds = 0;
                remainingSeconds = 0;
                UpdateDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error stopping timer: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CountdownTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                remainingSeconds--;

                if (remainingSeconds <= 0)
                {
                    countdownTimer.Stop();
                    isRunning = false;
                    minutesTextBox.ReadOnly = false;
                    startButton.Enabled = true;
                    stopButton.Enabled = false;
                    MessageBox.Show("Time's up! Your focus session is complete.", "Timer Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    UpdateDisplay();
                }
                else
                {
                    UpdateDisplay();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error in timer: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateDisplay()
        {
            int minutes = remainingSeconds / 60;
            int seconds = remainingSeconds % 60;
            timerLabel.Text = $"{minutes:D2}:{seconds:D2}";
        }

        private void Form_Load(object sender, EventArgs e)
        {
            stopButton.Enabled = false;
            timerLabel.Text = "00:00";
        }
    }
}

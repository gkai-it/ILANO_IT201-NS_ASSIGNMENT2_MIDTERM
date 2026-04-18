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
    public partial class MDIProductivityDashboard : Form
    {
        // Track open forms to prevent duplicates
        private DailyPlannerForm dailyPlannerForm = null;
        private HabitTrackerForm habitTrackerForm = null;
        private NotesJournalForm notesJournalForm = null;
        private FocusTimerForm focusTimerForm = null;
        private AboutForm aboutForm = null;

        public MDIProductivityDashboard()
        {
            InitializeComponent();
        }

        private void dailyPlannerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dailyPlannerForm == null || dailyPlannerForm.IsDisposed)
            {
                dailyPlannerForm = new DailyPlannerForm();
                dailyPlannerForm.MdiParent = this;
                dailyPlannerForm.Show();
            }
            else
            {
                dailyPlannerForm.BringToFront();
            }
        }

        private void habitTrackerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (habitTrackerForm == null || habitTrackerForm.IsDisposed)
            {
                habitTrackerForm = new HabitTrackerForm();
                habitTrackerForm.MdiParent = this;
                habitTrackerForm.Show();
            }
            else
            {
                habitTrackerForm.BringToFront();
            }
        }

        private void notesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (notesJournalForm == null || notesJournalForm.IsDisposed)
            {
                notesJournalForm = new NotesJournalForm();
                notesJournalForm.MdiParent = this;
                notesJournalForm.Show();
            }
            else
            {
                notesJournalForm.BringToFront();
            }
        }

        private void focusTimerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (focusTimerForm == null || focusTimerForm.IsDisposed)
            {
                focusTimerForm = new FocusTimerForm();
                focusTimerForm.MdiParent = this;
                focusTimerForm.Show();
            }
            else
            {
                focusTimerForm.BringToFront();
            }
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (aboutForm == null || aboutForm.IsDisposed)
            {
                aboutForm = new AboutForm();
                aboutForm.MdiParent = this;
                aboutForm.Show();
            }
            else
            {
                aboutForm.BringToFront();
            }
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

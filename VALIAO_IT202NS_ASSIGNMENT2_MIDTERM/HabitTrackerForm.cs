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
    public partial class HabitTrackerForm : Form
    {
        public HabitTrackerForm()
        {
            InitializeComponent();
        }

        private void HabitTrackerForm_Load(object sender, EventArgs e)
        {

        }

        private void AddHabit()
        {
            try
            {
                string habit = txtHabitName.Text.Trim();

                if (string.IsNullOrEmpty(habit))
                {
                    MessageBox.Show(
                        "Habit name cannot be empty.",
                        "Validation Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtHabitName.Focus();
                    return;
                }

                lstPending.Items.Add(habit);
                txtHabitName.Clear();
                txtHabitName.Focus();
                UpdateSummary();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void MarkDone()
        {
            try
            {
                if (lstPending.SelectedIndex < 0)
                {
                    MessageBox.Show(
                        "Please select a habit from the Pending list to mark as done.",
                        "No Selection",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                string habitName = lstPending.SelectedItem.ToString();
                string entry = string.Format("{0}  (done at {1})",
                    habitName, DateTime.Now.ToString("hh:mm tt"));

                lstCompleted.Items.Insert(0, entry);
                lstPending.Items.RemoveAt(lstPending.SelectedIndex);
                UpdateSummary();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void RemoveHabit()
        {
            if (lstPending.SelectedIndex >= 0)
            {
                lstPending.Items.RemoveAt(lstPending.SelectedIndex);
            }
            else if (lstCompleted.SelectedIndex >= 0)
            {
                lstCompleted.Items.RemoveAt(lstCompleted.SelectedIndex);
            }
            else
            {
                MessageBox.Show(
                    "Please select a habit from either the Pending or Completed list to remove.",
                    "No Selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            UpdateSummary();
        }

        private void UpdateSummary()
        {
            lblSummary.Text = string.Format(
                "{0} pending  |  {1} completed",
                lstPending.Items.Count,
                lstCompleted.Items.Count);
        }
        private void btnRemove_Click(object sender, EventArgs e)
        {
            RemoveHabit();
        }

        private void btnMarkDone_Click(object sender, EventArgs e)
        {
            MarkDone();
        }

        private void btnAddHabit_Click(object sender, EventArgs e)
        {
            AddHabit();
        }
    }
}

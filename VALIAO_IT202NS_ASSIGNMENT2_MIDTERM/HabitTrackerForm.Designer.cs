namespace VALIAO_IT202NS_ASSIGNMENT2_MIDTERM
{
    partial class HabitTrackerForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.grpCompleted = new System.Windows.Forms.GroupBox();
            this.lstCompleted = new System.Windows.Forms.ListBox();
            this.grpPending = new System.Windows.Forms.GroupBox();
            this.lstPending = new System.Windows.Forms.ListBox();
            this.lblSummary = new System.Windows.Forms.Label();
            this.grpInput = new System.Windows.Forms.GroupBox();
            this.btnRemove = new System.Windows.Forms.Button();
            this.btnMarkDone = new System.Windows.Forms.Button();
            this.btnAddHabit = new System.Windows.Forms.Button();
            this.txtHabitName = new System.Windows.Forms.TextBox();
            this.lblHabitName = new System.Windows.Forms.Label();
            this.grpCompleted.SuspendLayout();
            this.grpPending.SuspendLayout();
            this.grpInput.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpCompleted
            // 
            this.grpCompleted.Controls.Add(this.lstCompleted);
            this.grpCompleted.Location = new System.Drawing.Point(13, 13);
            this.grpCompleted.Margin = new System.Windows.Forms.Padding(4);
            this.grpCompleted.Name = "grpCompleted";
            this.grpCompleted.Padding = new System.Windows.Forms.Padding(4);
            this.grpCompleted.Size = new System.Drawing.Size(399, 197);
            this.grpCompleted.TabIndex = 1;
            this.grpCompleted.TabStop = false;
            this.grpCompleted.Text = "Completed Habits";
            // 
            // lstCompleted
            // 
            this.lstCompleted.FormattingEnabled = true;
            this.lstCompleted.ItemHeight = 16;
            this.lstCompleted.Location = new System.Drawing.Point(8, 23);
            this.lstCompleted.Margin = new System.Windows.Forms.Padding(4);
            this.lstCompleted.Name = "lstCompleted";
            this.lstCompleted.Size = new System.Drawing.Size(381, 164);
            this.lstCompleted.TabIndex = 0;
            // 
            // grpPending
            // 
            this.grpPending.Controls.Add(this.lstPending);
            this.grpPending.Location = new System.Drawing.Point(14, 218);
            this.grpPending.Margin = new System.Windows.Forms.Padding(4);
            this.grpPending.Name = "grpPending";
            this.grpPending.Padding = new System.Windows.Forms.Padding(4);
            this.grpPending.Size = new System.Drawing.Size(399, 197);
            this.grpPending.TabIndex = 2;
            this.grpPending.TabStop = false;
            this.grpPending.Text = "Pending Habits";
            // 
            // lstPending
            // 
            this.lstPending.FormattingEnabled = true;
            this.lstPending.ItemHeight = 16;
            this.lstPending.Location = new System.Drawing.Point(8, 23);
            this.lstPending.Margin = new System.Windows.Forms.Padding(4);
            this.lstPending.Name = "lstPending";
            this.lstPending.Size = new System.Drawing.Size(381, 164);
            this.lstPending.TabIndex = 1;
            // 
            // lblSummary
            // 
            this.lblSummary.AutoSize = true;
            this.lblSummary.Location = new System.Drawing.Point(253, 419);
            this.lblSummary.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(150, 16);
            this.lblSummary.TabIndex = 4;
            this.lblSummary.Text = "0 pending / 0 completed";
            // 
            // grpInput
            // 
            this.grpInput.Controls.Add(this.btnRemove);
            this.grpInput.Controls.Add(this.btnMarkDone);
            this.grpInput.Controls.Add(this.btnAddHabit);
            this.grpInput.Controls.Add(this.txtHabitName);
            this.grpInput.Controls.Add(this.lblHabitName);
            this.grpInput.Location = new System.Drawing.Point(14, 439);
            this.grpInput.Margin = new System.Windows.Forms.Padding(4);
            this.grpInput.Name = "grpInput";
            this.grpInput.Padding = new System.Windows.Forms.Padding(4);
            this.grpInput.Size = new System.Drawing.Size(399, 121);
            this.grpInput.TabIndex = 5;
            this.grpInput.TabStop = false;
            this.grpInput.Text = "Add Habit";
            // 
            // btnRemove
            // 
            this.btnRemove.Location = new System.Drawing.Point(268, 67);
            this.btnRemove.Margin = new System.Windows.Forms.Padding(4);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(121, 28);
            this.btnRemove.TabIndex = 4;
            this.btnRemove.Text = "Remove";
            this.btnRemove.UseVisualStyleBackColor = true;
            // 
            // btnMarkDone
            // 
            this.btnMarkDone.Location = new System.Drawing.Point(138, 67);
            this.btnMarkDone.Margin = new System.Windows.Forms.Padding(4);
            this.btnMarkDone.Name = "btnMarkDone";
            this.btnMarkDone.Size = new System.Drawing.Size(121, 28);
            this.btnMarkDone.TabIndex = 3;
            this.btnMarkDone.Text = "Mark as Done";
            this.btnMarkDone.UseVisualStyleBackColor = true;
            // 
            // btnAddHabit
            // 
            this.btnAddHabit.Location = new System.Drawing.Point(11, 67);
            this.btnAddHabit.Margin = new System.Windows.Forms.Padding(4);
            this.btnAddHabit.Name = "btnAddHabit";
            this.btnAddHabit.Size = new System.Drawing.Size(119, 28);
            this.btnAddHabit.TabIndex = 2;
            this.btnAddHabit.Text = "Add Habit";
            this.btnAddHabit.UseVisualStyleBackColor = true;
            // 
            // txtHabitName
            // 
            this.txtHabitName.Location = new System.Drawing.Point(104, 27);
            this.txtHabitName.Margin = new System.Windows.Forms.Padding(4);
            this.txtHabitName.Name = "txtHabitName";
            this.txtHabitName.Size = new System.Drawing.Size(285, 22);
            this.txtHabitName.TabIndex = 1;
            // 
            // lblHabitName
            // 
            this.lblHabitName.AutoSize = true;
            this.lblHabitName.Location = new System.Drawing.Point(8, 31);
            this.lblHabitName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHabitName.Name = "lblHabitName";
            this.lblHabitName.Size = new System.Drawing.Size(82, 16);
            this.lblHabitName.TabIndex = 0;
            this.lblHabitName.Text = "Habit Name:";
            // 
            // HabitTrackerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(423, 573);
            this.Controls.Add(this.grpInput);
            this.Controls.Add(this.lblSummary);
            this.Controls.Add(this.grpPending);
            this.Controls.Add(this.grpCompleted);
            this.Name = "HabitTrackerForm";
            this.Text = "HabitTrackerForm";
            this.Load += new System.EventHandler(this.HabitTrackerForm_Load);
            this.grpCompleted.ResumeLayout(false);
            this.grpPending.ResumeLayout(false);
            this.grpInput.ResumeLayout(false);
            this.grpInput.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpCompleted;
        private System.Windows.Forms.ListBox lstCompleted;
        private System.Windows.Forms.GroupBox grpPending;
        private System.Windows.Forms.ListBox lstPending;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.GroupBox grpInput;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Button btnMarkDone;
        private System.Windows.Forms.Button btnAddHabit;
        private System.Windows.Forms.TextBox txtHabitName;
        private System.Windows.Forms.Label lblHabitName;
    }
}
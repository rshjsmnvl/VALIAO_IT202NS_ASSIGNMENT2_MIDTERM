namespace VALIAO_IT202NS_ASSIGNMENT2_MIDTERM
{
    partial class NotesForm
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
            this.rtbNotes = new System.Windows.Forms.RichTextBox();
            this.lblCharCount = new System.Windows.Forms.Label();
            this.grpInput = new System.Windows.Forms.GroupBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSaveNote = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.grpSaved = new System.Windows.Forms.GroupBox();
            this.lstSavedNotes = new System.Windows.Forms.ListBox();
            this.grpInput.SuspendLayout();
            this.grpSaved.SuspendLayout();
            this.SuspendLayout();
            // 
            // rtbNotes
            // 
            this.rtbNotes.Location = new System.Drawing.Point(13, 87);
            this.rtbNotes.Margin = new System.Windows.Forms.Padding(4);
            this.rtbNotes.Name = "rtbNotes";
            this.rtbNotes.Size = new System.Drawing.Size(760, 216);
            this.rtbNotes.TabIndex = 9;
            this.rtbNotes.Text = "";
            this.rtbNotes.TextChanged += new System.EventHandler(this.rtbNotes_TextChanged);
            // 
            // lblCharCount
            // 
            this.lblCharCount.AutoSize = true;
            this.lblCharCount.Location = new System.Drawing.Point(21, 311);
            this.lblCharCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCharCount.Name = "lblCharCount";
            this.lblCharCount.Size = new System.Drawing.Size(90, 16);
            this.lblCharCount.TabIndex = 8;
            this.lblCharCount.Text = "0 character{s}";
            // 
            // grpInput
            // 
            this.grpInput.Controls.Add(this.btnDelete);
            this.grpInput.Controls.Add(this.btnNew);
            this.grpInput.Controls.Add(this.btnClear);
            this.grpInput.Controls.Add(this.btnSaveNote);
            this.grpInput.Controls.Add(this.lblTitle);
            this.grpInput.Controls.Add(this.txtTitle);
            this.grpInput.Location = new System.Drawing.Point(13, 13);
            this.grpInput.Margin = new System.Windows.Forms.Padding(4);
            this.grpInput.Name = "grpInput";
            this.grpInput.Padding = new System.Windows.Forms.Padding(4);
            this.grpInput.Size = new System.Drawing.Size(761, 66);
            this.grpInput.TabIndex = 6;
            this.grpInput.TabStop = false;
            this.grpInput.Text = "Note";
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(691, 25);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(4);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(63, 28);
            this.btnDelete.TabIndex = 4;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(556, 25);
            this.btnNew.Margin = new System.Windows.Forms.Padding(4);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(60, 28);
            this.btnNew.TabIndex = 3;
            this.btnNew.Text = "New";
            this.btnNew.UseVisualStyleBackColor = true;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(624, 25);
            this.btnClear.Margin = new System.Windows.Forms.Padding(4);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(59, 28);
            this.btnClear.TabIndex = 3;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnSaveNote
            // 
            this.btnSaveNote.Location = new System.Drawing.Point(448, 25);
            this.btnSaveNote.Margin = new System.Windows.Forms.Padding(4);
            this.btnSaveNote.Name = "btnSaveNote";
            this.btnSaveNote.Size = new System.Drawing.Size(100, 28);
            this.btnSaveNote.TabIndex = 2;
            this.btnSaveNote.Text = "Save Note";
            this.btnSaveNote.UseVisualStyleBackColor = true;
            this.btnSaveNote.Click += new System.EventHandler(this.btnSaveNote_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(8, 31);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(55, 16);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Subject:";
            // 
            // txtTitle
            // 
            this.txtTitle.Location = new System.Drawing.Point(66, 27);
            this.txtTitle.Margin = new System.Windows.Forms.Padding(4);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(373, 22);
            this.txtTitle.TabIndex = 0;
            // 
            // grpSaved
            // 
            this.grpSaved.Controls.Add(this.lstSavedNotes);
            this.grpSaved.Location = new System.Drawing.Point(782, 13);
            this.grpSaved.Margin = new System.Windows.Forms.Padding(4);
            this.grpSaved.Name = "grpSaved";
            this.grpSaved.Padding = new System.Windows.Forms.Padding(4);
            this.grpSaved.Size = new System.Drawing.Size(247, 314);
            this.grpSaved.TabIndex = 7;
            this.grpSaved.TabStop = false;
            this.grpSaved.Text = "Saved Notes";
            // 
            // lstSavedNotes
            // 
            this.lstSavedNotes.FormattingEnabled = true;
            this.lstSavedNotes.ItemHeight = 16;
            this.lstSavedNotes.Location = new System.Drawing.Point(8, 18);
            this.lstSavedNotes.Margin = new System.Windows.Forms.Padding(4);
            this.lstSavedNotes.Name = "lstSavedNotes";
            this.lstSavedNotes.Size = new System.Drawing.Size(229, 276);
            this.lstSavedNotes.TabIndex = 0;
            this.lstSavedNotes.SelectedIndexChanged += new System.EventHandler(this.lstSavedNotes_SelectedIndexChanged);
            // 
            // NotesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1041, 339);
            this.Controls.Add(this.rtbNotes);
            this.Controls.Add(this.lblCharCount);
            this.Controls.Add(this.grpInput);
            this.Controls.Add(this.grpSaved);
            this.Name = "NotesForm";
            this.Text = "NotesForm";
            this.Load += new System.EventHandler(this.NotesForm_Load);
            this.grpInput.ResumeLayout(false);
            this.grpInput.PerformLayout();
            this.grpSaved.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RichTextBox rtbNotes;
        private System.Windows.Forms.Label lblCharCount;
        private System.Windows.Forms.GroupBox grpInput;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnSaveNote;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.GroupBox grpSaved;
        private System.Windows.Forms.ListBox lstSavedNotes;
    }
}
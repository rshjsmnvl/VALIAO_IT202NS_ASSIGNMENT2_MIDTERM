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
    public partial class AboutForm : Form
    {
        public AboutForm()
        {
            InitializeComponent();
        }

        private void AboutForm_Load(object sender, EventArgs e)
        {
            lblDescription.Text =
                "Welcome to the Productivity and Habit Tracker System. This application\r\n" +
                "serves as a centralized command center for your personal goals.";
            AddInfoRow(grpInfo, "System:", "Productivity and Habit Tracker MDI System", 20);
            AddInfoRow(grpInfo, "Framework:", "C# Windows Forms (.NET Framework 4.7.2)", 40);
            AddInfoRow(grpInfo, "Developer:", "Pacardo, David Clark S.", 60);
        }
        private void AddInfoRow(GroupBox parent, string labelText, string valueText, int y)
        {
            Label lbl = new Label();
            lbl.Text = labelText;
            lbl.Location = new System.Drawing.Point(10, y);
            lbl.Size = new System.Drawing.Size(80, 18);
            lbl.Font = new System.Drawing.Font(this.Font, System.Drawing.FontStyle.Bold);
            lbl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            Label val = new Label();
            val.Text = valueText;
            val.Location = new System.Drawing.Point(92, y);
            val.Size = new System.Drawing.Size(278, 18);
            val.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            parent.Controls.Add(lbl);
            parent.Controls.Add(val);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

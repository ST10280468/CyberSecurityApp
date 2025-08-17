using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace CyberSecurityApp
{
    public partial class ActivityLogForm : Form
    {
        private List<string> activityLog;

        public ActivityLogForm(List<string> activityLog)
        {
            InitializeComponent();
            this.activityLog = activityLog;
            LoadLog();
        }

        private ListBox lstActivityLog;

        private void InitializeComponent()
        {
            this.Text = "Activity Log";
            this.Size = new System.Drawing.Size(400, 400);

            lstActivityLog = new ListBox()
            {
                Dock = DockStyle.Fill
            };

            this.Controls.Add(lstActivityLog);
        }

        public void LoadLog()
        {
            lstActivityLog.Items.Clear();
            foreach (var logItem in activityLog)
            {
                lstActivityLog.Items.Add(logItem);
            }
        }
    }
}

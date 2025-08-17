using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace CyberSecurityApp
{
    public partial class MainForm : Form
    {
        private List<(string Title, string Description, DateTime? Reminder, bool IsCompleted, bool ReminderShown)> tasks;
        private List<string> activityLog = new List<string>();
        private Timer reminderTimer;

        private TextBox txtChatInput;
        private ListBox lstChat;
        private TextBox txtTaskTitle;
        private TextBox txtTaskDesc;
        private CheckBox chkReminder;
        private DateTimePicker dtpReminder;
        private Button btnSend;
        private Button btnAddTask;
        private Button btnDeleteTask;
        private Button btnMarkComplete;
        private Button btnShowActivityLog;
        private Button btnResetChat;
        private ListBox lstTasks;

        private string lastBotPrompt = "";
        private int failedAttempts = 0;

        public MainForm()
        {
            InitializeComponent();
            tasks = new List<(string, string, DateTime?, bool, bool)>();

            reminderTimer = new Timer();
            reminderTimer.Interval = 60000;
            reminderTimer.Tick += ReminderTimer_Tick;
            reminderTimer.Start();
        }

        private void InitializeComponent()
        {
            this.Text = "Cybersecurity Task Assistant";
            this.Size = new System.Drawing.Size(800, 600);

            txtChatInput = new TextBox() { Location = new System.Drawing.Point(20, 20), Width = 500 };
            this.Controls.Add(txtChatInput);

            btnSend = new Button() { Text = "Send", Location = new System.Drawing.Point(530, 18) };
            btnSend.Click += btnSend_Click;
            this.Controls.Add(btnSend);

            btnResetChat = new Button() { Text = "Reset Chat", Location = new System.Drawing.Point(630, 18) };
            btnResetChat.Click += BtnResetChat_Click;
            this.Controls.Add(btnResetChat);

            lstChat = new ListBox() { Location = new System.Drawing.Point(20, 50), Width = 600, Height = 150 };
            this.Controls.Add(lstChat);

            txtTaskTitle = new TextBox() { Location = new System.Drawing.Point(20, 220), Width = 300 };
            this.Controls.Add(txtTaskTitle);

            txtTaskDesc = new TextBox() { Location = new System.Drawing.Point(20, 250), Width = 300, Height = 60, Multiline = true };
            this.Controls.Add(txtTaskDesc);

            chkReminder = new CheckBox() { Text = "Set Reminder", Location = new System.Drawing.Point(20, 320) };
            this.Controls.Add(chkReminder);

            dtpReminder = new DateTimePicker()
            {
                Location = new System.Drawing.Point(120, 318),
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd MMM yyyy HH:mm"
            };
            this.Controls.Add(dtpReminder);

            btnAddTask = new Button() { Text = "Add Task", Location = new System.Drawing.Point(20, 350) };
            btnAddTask.Click += btnAddTask_Click;
            this.Controls.Add(btnAddTask);

            btnDeleteTask = new Button() { Text = "Delete Task", Location = new System.Drawing.Point(110, 350) };
            btnDeleteTask.Click += btnDeleteTask_Click;
            this.Controls.Add(btnDeleteTask);

            btnMarkComplete = new Button() { Text = "Mark Complete", Location = new System.Drawing.Point(210, 350) };
            btnMarkComplete.Click += btnMarkComplete_Click;
            this.Controls.Add(btnMarkComplete);

            lstTasks = new ListBox() { Location = new System.Drawing.Point(350, 220), Width = 300, Height = 200 };
            this.Controls.Add(lstTasks);

            btnShowActivityLog = new Button() { Text = "Show Activity Log", Location = new System.Drawing.Point(20, 400) };
            btnShowActivityLog.Click += BtnShowActivityLog_Click;
            this.Controls.Add(btnShowActivityLog);
        }

        private void BtnResetChat_Click(object sender, EventArgs e)
        {
            lstChat.Items.Clear();
            txtChatInput.Clear();
            lastBotPrompt = "";
            failedAttempts = 0;
            lstChat.Items.Add("Bot: Chat has been reset. How can I assist you?");
        }

        private void BtnShowActivityLog_Click(object sender, EventArgs e)
        {
            ActivityLogForm logForm = new ActivityLogForm(activityLog);
            logForm.Show();
        }

        private void AddToActivityLog(string action)
        {
            string timestampedAction = $"{DateTime.Now:G} - {action}";
            activityLog.Add(timestampedAction);
            if (activityLog.Count > 10)
                activityLog.RemoveAt(0);
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            string userInput = txtChatInput.Text.Trim();
            if (string.IsNullOrEmpty(userInput)) return;

            lstChat.Items.Add("You: " + userInput);
            txtChatInput.Clear();

            string inputLower = userInput.ToLower();
            bool handled = false;

            // Handle deletion continuation
            if (lastBotPrompt == "awaiting_task_to_delete")
            {
                string titleToDelete = userInput.Trim();
                int foundIndex = tasks.FindIndex(t => t.Title.Equals(titleToDelete, StringComparison.OrdinalIgnoreCase));

                if (foundIndex >= 0)
                {
                    string deletedTitle = tasks[foundIndex].Title;
                    tasks.RemoveAt(foundIndex);
                    lstTasks.Items.RemoveAt(foundIndex);
                    lstChat.Items.Add($"Bot: Task \"{deletedTitle}\" has been deleted.");
                    AddToActivityLog($"Task deleted via chat: '{deletedTitle}'");
                }
                else
                {
                    lstChat.Items.Add($"Bot: I couldn’t find a task titled \"{titleToDelete}\".");
                }

                lastBotPrompt = "";
                handled = true;
            }

            // Handle marking task complete continuation
            if (lastBotPrompt == "awaiting_task_to_mark")
            {
                string titleToMark = userInput.Trim();
                int foundIndex = tasks.FindIndex(t => t.Title.Equals(titleToMark, StringComparison.OrdinalIgnoreCase));

                if (foundIndex >= 0)
                {
                    var task = tasks[foundIndex];
                    task.IsCompleted = true;
                    tasks[foundIndex] = task;
                    lstTasks.Items[foundIndex] = TaskToString(task);

                    lstChat.Items.Add($"Bot: Task \"{task.Title}\" has been marked as complete.");
                    AddToActivityLog($"Task completed via chat: '{task.Title}'");
                }
                else
                {
                    lstChat.Items.Add($"Bot: I couldn’t find a task titled \"{titleToMark}\". Please try again.");
                    return; // Wait for valid task title again
                }

                lastBotPrompt = "";
                handled = true;
            }

            if (!handled && lastBotPrompt == "awaiting_reminder_confirmation")
            {
                if (userInput.StartsWith("yes", StringComparison.OrdinalIgnoreCase))
                {
                    int days = 1;
                    var parts = userInput.Split(' ');
                    for (int i = 0; i < parts.Length - 1; i++)
                    {
                        if (parts[i] == "in" && int.TryParse(parts[i + 1], out int parsedDays))
                        {
                            days = parsedDays;
                            break;
                        }
                    }

                    chkReminder.Checked = true;
                    dtpReminder.Value = DateTime.Now.AddDays(days);
                    lstChat.Items.Add($"Bot: Got it! I'll remind you in {days} day(s).");
                    lastBotPrompt = "";
                    handled = true;
                }
                else if (userInput.Equals("no", StringComparison.OrdinalIgnoreCase))
                {
                    lstChat.Items.Add("Bot: Okay, no reminder will be set.");
                    lastBotPrompt = "";
                    handled = true;
                }
                else
                {
                    lstChat.Items.Add("Bot: Please reply with 'yes' or 'no'.");
                    return;
                }
            }

            // Chat-based deletion prompt
            if (!handled && inputLower.StartsWith("delete task"))
            {
                lstChat.Items.Add("Bot: Which task would you like to delete? Please provide the exact title.");
                lastBotPrompt = "awaiting_task_to_delete";
                handled = true;
            }

            // Chat-based marking task complete prompt
            if (!handled && (inputLower.StartsWith("mark task") || inputLower.StartsWith("complete task")))
            {
                if (tasks.Count == 0)
                {
                    lstChat.Items.Add("Bot: You have no tasks to mark complete.");
                }
                else
                {
                    lstChat.Items.Add("Bot: Which task would you like to mark as complete? Please type the exact task title.");
                    lastBotPrompt = "awaiting_task_to_mark";
                }
                handled = true;
            }

            if (!handled && inputLower.StartsWith("remind me to"))
            {
                string taskTitle = userInput.Substring(13).Trim();
                if (!string.IsNullOrWhiteSpace(taskTitle))
                {
                    txtTaskTitle.Text = taskTitle;
                    txtTaskDesc.Text = "Reminder: " + taskTitle;
                    dtpReminder.Value = DateTime.Now.AddDays(1);
                    chkReminder.Checked = true;

                    lstChat.Items.Add($"Bot: Reminder set for '{taskTitle}' on {dtpReminder.Value.ToShortDateString()}.");
                    AddToActivityLog($"Reminder set: '{taskTitle}' on {dtpReminder.Value:g}");
                    handled = true;
                }
            }

            if (!handled && (inputLower.StartsWith("add a task to") || inputLower.StartsWith("add task to")))
            {
                int idx = inputLower.IndexOf("add task to") >= 0 ? 11 : 13;
                string taskTitle = userInput.Substring(idx).Trim();

                if (!string.IsNullOrWhiteSpace(taskTitle))
                {
                    txtTaskTitle.Text = taskTitle;
                    txtTaskDesc.Text = "Suggested: " + taskTitle;
                    lstChat.Items.Add($"Bot: Task added: '{taskTitle}'. Would you like to set a reminder?");
                    lastBotPrompt = "awaiting_reminder_confirmation";
                    handled = true;
                }
            }

            if (!handled && (inputLower.Contains("what have you done for me") || inputLower.Contains("show activity log")))
            {
                lstChat.Items.Add("Bot: Here’s a summary of recent actions:");
                int i = 1;
                foreach (var logItem in activityLog)
                {
                    lstChat.Items.Add($"{i++}. {logItem}");
                }
                if (activityLog.Count == 0)
                    lstChat.Items.Add(" - No recent actions found.");
                handled = true;
            }

            if (!handled)
            {
                failedAttempts++;
                lstChat.Items.Add("Bot: I didn’t understand that. Try adding a task using 'Add task to [Title]'.");

                if (failedAttempts >= 3)
                {
                    lstChat.Items.Add("Bot: Too many failed attempts. Resetting chat...");
                    BtnResetChat_Click(sender, e);
                }
            }
            else
            {
                failedAttempts = 0;
            }
        }

        private void btnAddTask_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTaskTitle.Text))
            {
                MessageBox.Show("Please enter a task title.");
                return;
            }

            var task = (
                Title: txtTaskTitle.Text,
                Description: txtTaskDesc.Text,
                Reminder: chkReminder.Checked ? (DateTime?)dtpReminder.Value : null,
                IsCompleted: false,
                ReminderShown: false
            );

            tasks.Add(task);
            lstTasks.Items.Add(TaskToString(task));
            lstChat.Items.Add($"Bot: Task \"{task.Title}\" added successfully.");
            AddToActivityLog($"Task added: '{task.Title}'");

            txtTaskTitle.Clear();
            txtTaskDesc.Clear();
            chkReminder.Checked = false;
            dtpReminder.Value = DateTime.Now;
        }

        private void btnDeleteTask_Click(object sender, EventArgs e)
        {
            int index = lstTasks.SelectedIndex;
            if (index >= 0)
            {
                string title = tasks[index].Title;
                tasks.RemoveAt(index);
                lstTasks.Items.RemoveAt(index);
                lstChat.Items.Add($"Bot: Task \"{title}\" deleted.");
                AddToActivityLog($"Task deleted: '{title}'");
            }
        }

        private void btnMarkComplete_Click(object sender, EventArgs e)
        {
            int index = lstTasks.SelectedIndex;
            if (index >= 0)
            {
                var task = tasks[index];
                task.IsCompleted = true;
                tasks[index] = task;
                lstTasks.Items[index] = TaskToString(task);
                lstChat.Items.Add($"Bot: Task \"{task.Title}\" marked as complete.");
                AddToActivityLog($"Task completed: '{task.Title}'");
            }
        }

        private void ReminderTimer_Tick(object sender, EventArgs e)
        {
            for (int i = 0; i < tasks.Count; i++)
            {
                var task = tasks[i];
                if (task.Reminder.HasValue && !task.IsCompleted && !task.ReminderShown)
                {
                    if (DateTime.Now >= task.Reminder.Value)
                    {
                        MessageBox.Show($"Reminder: {task.Title}", "Cybersecurity Task Reminder");
                        task.ReminderShown = true;
                        tasks[i] = task;
                        lstChat.Items.Add("Bot: Reminder triggered for task - " + task.Title);
                        AddToActivityLog($"Reminder triggered for task: '{task.Title}'");
                    }
                }
            }
        }

        private string TaskToString((string Title, string Description, DateTime? Reminder, bool IsCompleted, bool ReminderShown) task)
        {
            return $"{task.Title} | {(task.IsCompleted ? "✅ Completed" : "❌ Pending")} | Reminder: {(task.Reminder.HasValue ? task.Reminder.Value.ToString("g") : "None")}";
        }
    }
}

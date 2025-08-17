using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace CyberSecurityApp
{
    public partial class QuizForm : Form
    {
        private List<QuizQuestion> questions;
        private int currentQuestionIndex = 0;
        private int score = 0;

        // GUI controls
        private Label lblQuestion;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private RadioButton radioButton3;
        private RadioButton radioButton4;
        private Button btnSubmit;
        private Button btnNext;
        private Label lblFeedback;

        public QuizForm()
        {
            InitializeComponent();
            LoadQuestions();
            DisplayQuestion();
        }

        private void InitializeComponent()
        {
            this.Text = "Cybersecurity Quiz";
            this.Size = new Size(600, 400);
            this.StartPosition = FormStartPosition.CenterParent;

            lblQuestion = new Label()
            {
                Location = new Point(20, 20),
                Size = new Size(540, 60),
                Font = new Font("Segoe UI", 11),
                Text = "Question goes here",
                AutoSize = false
            };
            this.Controls.Add(lblQuestion);

            radioButton1 = new RadioButton() { Location = new Point(40, 100), Width = 500 };
            radioButton2 = new RadioButton() { Location = new Point(40, 130), Width = 500 };
            radioButton3 = new RadioButton() { Location = new Point(40, 160), Width = 500 };
            radioButton4 = new RadioButton() { Location = new Point(40, 190), Width = 500 };

            this.Controls.Add(radioButton1);
            this.Controls.Add(radioButton2);
            this.Controls.Add(radioButton3);
            this.Controls.Add(radioButton4);

            btnSubmit = new Button()
            {
                Text = "Submit",
                Location = new Point(40, 230),
                Width = 100
            };
            btnSubmit.Click += btnSubmit_Click;
            this.Controls.Add(btnSubmit);

            btnNext = new Button()
            {
                Text = "Next",
                Location = new Point(160, 230),
                Width = 100,
                Enabled = false
            };
            btnNext.Click += btnNext_Click;
            this.Controls.Add(btnNext);

            lblFeedback = new Label()
            {
                Location = new Point(40, 270),
                Size = new Size(500, 60),
                Font = new Font("Segoe UI", 10, FontStyle.Italic),
                ForeColor = Color.DarkGreen
            };
            this.Controls.Add(lblFeedback);
        }

        private void LoadQuestions()
        {
            questions = new List<QuizQuestion>
            {
                new QuizQuestion("What should you do if you receive an email asking for your password?",
                    new string[] { "Reply with your password", "Delete the email", "Report the email as phishing", "Ignore it" },
                    2, "Correct! Reporting phishing emails helps prevent scams."),

                new QuizQuestion("True or False: Using '123456' as your password is safe.",
                    new string[] { "True", "False" },
                    1, "Correct! Weak passwords are easily cracked."),

                new QuizQuestion("Which of these is a sign of a phishing website?",
                    new string[] { "HTTPS in the URL", "Spelling errors and suspicious pop-ups", "A padlock symbol", "Clear privacy policy" },
                    1, "Correct! Spelling errors and pop-ups are red flags."),

                new QuizQuestion("What is the best way to create a strong password?",
                    new string[] { "Use your birthdate", "Use a mix of letters, numbers, and symbols", "Use 'password123'", "Use your name" },
                    1, "Correct! Strong passwords use mixed characters."),

                new QuizQuestion("What does 2FA stand for?",
                    new string[] { "Two-Factor Authentication", "Two-Factor Access", "Twice Failed Attempt", "Trusted Firewall Application" },
                    0, "Correct! 2FA provides an extra layer of security."),

                new QuizQuestion("Which one is a good cybersecurity habit?",
                    new string[] { "Clicking unknown links", "Using the same password", "Installing updates regularly", "Sharing passwords" },
                    2, "Correct! Updates fix security flaws."),

                new QuizQuestion("True or False: Public Wi-Fi is always safe to use.",
                    new string[] { "True", "False" },
                    1, "Correct! Public Wi-Fi can be risky if unsecured."),

                new QuizQuestion("What type of attack tricks users into revealing sensitive info?",
                    new string[] { "Malware", "Phishing", "Firewall", "Encryption" },
                    1, "Correct! Phishing aims to steal personal data."),

                new QuizQuestion("What should you do if your device is infected with malware?",
                    new string[] { "Ignore it", "Unplug your charger", "Run antivirus software", "Call your friend" },
                    2, "Correct! Antivirus helps remove threats."),

                new QuizQuestion("What is the purpose of a firewall?",
                    new string[] { "Heat protection", "Blocking unwanted network traffic", "Improving Wi-Fi speed", "Opening popups" },
                    1, "Correct! Firewalls protect against unauthorized access.")
            };
        }

        private void DisplayQuestion()
        {
            if (currentQuestionIndex >= questions.Count)
            {
                MessageBox.Show($"Quiz complete! Your score: {score}/{questions.Count}\n" +
                                (score >= 7 ? "Great job! You're a cybersecurity pro!" : "Keep learning to stay safe online!"));
                this.Close();
                return;
            }

            var q = questions[currentQuestionIndex];
            lblQuestion.Text = q.Text;

            radioButton1.Text = q.Options.Length > 0 ? q.Options[0] : "";
            radioButton2.Text = q.Options.Length > 1 ? q.Options[1] : "";
            radioButton3.Text = q.Options.Length > 2 ? q.Options[2] : "";
            radioButton4.Text = q.Options.Length > 3 ? q.Options[3] : "";

            radioButton1.Visible = q.Options.Length > 0;
            radioButton2.Visible = q.Options.Length > 1;
            radioButton3.Visible = q.Options.Length > 2;
            radioButton4.Visible = q.Options.Length > 3;

            radioButton1.ForeColor = Color.Black;
            radioButton2.ForeColor = Color.Black;
            radioButton3.ForeColor = Color.Black;
            radioButton4.ForeColor = Color.Black;

            lblFeedback.Text = "";
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            var q = questions[currentQuestionIndex];

            int selected = -1;
            if (radioButton1.Checked) selected = 0;
            else if (radioButton2.Checked) selected = 1;
            else if (radioButton3.Checked) selected = 2;
            else if (radioButton4.Checked) selected = 3;

            if (selected == -1)
            {
                MessageBox.Show("Please select an answer.");
                return;
            }

            if (selected == q.CorrectAnswerIndex)
            {
                score++;
                lblFeedback.Text = "✅ " + q.Feedback;
            }
            else
            {
                lblFeedback.Text = "❌ Incorrect. " + q.Feedback;
            }

            for (int i = 0; i < q.Options.Length; i++)
            {
                RadioButton rb = GetRadioButton(i);
                if (rb != null)
                {
                    if (i == q.CorrectAnswerIndex)
                        rb.ForeColor = Color.Green;
                    else if (i == selected)
                        rb.ForeColor = Color.Red;
                }
            }

            btnSubmit.Enabled = false;
            btnNext.Enabled = true;
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            currentQuestionIndex++;
            btnSubmit.Enabled = true;
            btnNext.Enabled = false;

            radioButton1.Checked = false;
            radioButton2.Checked = false;
            radioButton3.Checked = false;
            radioButton4.Checked = false;

            DisplayQuestion();
        }

        private RadioButton GetRadioButton(int index)
        {
            switch (index)
            {
                case 0: return radioButton1;
                case 1: return radioButton2;
                case 2: return radioButton3;
                case 3: return radioButton4;
                default: return null;
            }
        }
    }

    public class QuizQuestion
    {
        public string Text { get; }
        public string[] Options { get; }
        public int CorrectAnswerIndex { get; }
        public string Feedback { get; }

        public QuizQuestion(string text, string[] options, int correctAnswerIndex, string feedback)
        {
            Text = text;
            Options = options;
            CorrectAnswerIndex = correctAnswerIndex;
            Feedback = feedback;
        }
    }
}
